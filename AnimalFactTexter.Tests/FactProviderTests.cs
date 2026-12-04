using AnimalFactTexter;
using Xunit;

namespace AnimalFactTexter.Tests;

public class FactProviderTests
{
    [Fact]
    public void GetRandomFact_ReturnsText()
    {
        var fact = new FactProvider().GetRandomFact();
        Assert.False(string.IsNullOrWhiteSpace(fact));
    }

    [Fact]
    public void AllFacts_AreShortEnoughForOnePushMessage()
    {
        foreach (var fact in FactProvider.All)
            Assert.True(fact.Length <= 110, $"Too long ({fact.Length}): {fact}");
    }

    [Fact]
    public void AllFacts_AreUnique()
    {
        Assert.Equal(FactProvider.All.Count, FactProvider.All.Distinct().Count());
    }
}