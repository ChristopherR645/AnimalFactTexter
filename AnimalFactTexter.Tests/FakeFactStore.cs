using AnimalFactTexter;

namespace AnimalFactTexter.Tests;

public class FakeFactStore : IFactStore
{
    private readonly List<string> _all;
    private readonly List<string> _unseen;

    public int ResetCount { get; private set; }

    public FakeFactStore(params string[] facts)
    {
        _all = facts.ToList();
        _unseen = facts.ToList();
    }

    public Task<string?> TryTakeUnseenFactAsync(CancellationToken ct = default)
    {
        if (_unseen.Count == 0)
        {
            return Task.FromResult<string?>(null);
        }

        var fact = _unseen[0];
        _unseen.RemoveAt(0);
        return Task.FromResult<string?>(fact);
    }

    public Task<int> ResetAllAsync(CancellationToken ct = default)
    {
        ResetCount++;
        _unseen.Clear();
        _unseen.AddRange(_all);
        return Task.FromResult(_all.Count);
    }
}