namespace AnimalFactTexter;

public interface IFactStore
{
    /// Picks a random unseen fact, marks it seen, and returns its text.
    /// Returns null when every fact has been seen.
    Task<string?> TryTakeUnseenFactAsync(CancellationToken ct = default);

    /// Marks every fact as unseen again. Returns the number of rows changed.
    Task<int> ResetAllAsync(CancellationToken ct = default);
}