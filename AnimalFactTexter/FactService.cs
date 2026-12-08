namespace AnimalFactTexter;

public class FactService
{
    private readonly IFactStore _store;

    public FactService(IFactStore store) => _store = store;

    public async Task<string> GetNextFactAsync(CancellationToken ct = default)
    {
        var fact = await _store.TryTakeUnseenFactAsync(ct);
        if (fact is not null)
        {
            return fact;
        }

        // Every fact has been used, so start a new cycle.
        await _store.ResetAllAsync(ct);

        return await _store.TryTakeUnseenFactAsync(ct)
            ?? throw new InvalidOperationException("The Facts table is empty.");
    }
}