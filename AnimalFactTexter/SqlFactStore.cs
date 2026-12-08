using Microsoft.EntityFrameworkCore;

namespace AnimalFactTexter;

public class SqlFactStore : IFactStore
{
    private readonly AnimalFactsContext _db;

    public SqlFactStore(AnimalFactsContext db) => _db = db;

    public async Task<string?> TryTakeUnseenFactAsync(CancellationToken ct = default)
    {
        // With retry-on-failure enabled, a manual transaction must run inside the execution strategy.
        var strategy = _db.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            // UPDLOCK + READPAST: lock the row we pick, and skip rows another run has locked.
            var picked = await _db.Facts
                .FromSqlRaw("""
                    SELECT TOP (1) * FROM Facts WITH (UPDLOCK, READPAST, ROWLOCK)
                    WHERE SeenAt IS NULL
                    ORDER BY NEWID()
                    """)
                .AsNoTracking()
                .Select(f => new { f.Id, f.Text })
                .FirstOrDefaultAsync(ct);

            if (picked is null)
            {
                return null;   // nothing changed; the transaction rolls back when disposed
            }

            await _db.Facts
                .Where(f => f.Id == picked.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(f => f.SeenAt, DateTime.UtcNow), ct);

            await tx.CommitAsync(ct);
            return picked.Text;
        });
    }

    public async Task<int> ResetAllAsync(CancellationToken ct = default)
    {
        return await _db.Facts
            .Where(f => f.SeenAt != null)
            .ExecuteUpdateAsync(s => s.SetProperty(f => f.SeenAt, (DateTime?)null), ct);
    }
}