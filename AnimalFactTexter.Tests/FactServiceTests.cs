using AnimalFactTexter;
using Xunit;

namespace AnimalFactTexter.Tests;

public class FactServiceTests
{
    [Fact]
    public async Task DoesNotReset_WhileUnseenFactsRemain()
    {
        var store = new FakeFactStore("A", "B");
        var service = new FactService(store);

        await service.GetNextFactAsync();
        await service.GetNextFactAsync();

        Assert.Equal(0, store.ResetCount);
    }

    [Fact]
    public async Task Resets_OnlyAfterEveryFactHasBeenSeen()
    {
        var store = new FakeFactStore("A", "B");
        var service = new FactService(store);

        await service.GetNextFactAsync();
        await service.GetNextFactAsync();
        var third = await service.GetNextFactAsync();

        Assert.Equal(1, store.ResetCount);
        Assert.Equal("A", third);
    }

    [Fact]
    public async Task NeverRepeatsAFact_WithinOneCycle()
    {
        var store = new FakeFactStore("A", "B", "C", "D", "E");
        var service = new FactService(store);

        var seen = new List<string>();
        for (var i = 0; i < 5; i++)
        {
            seen.Add(await service.GetNextFactAsync());
        }

        Assert.Equal(5, seen.Distinct().Count());
    }

    [Fact]
    public async Task Throws_WhenThereAreNoFacts()
    {
        var service = new FactService(new FakeFactStore());

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetNextFactAsync());
    }
}