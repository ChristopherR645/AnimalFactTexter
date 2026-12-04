namespace AnimalFactTexter;

public class FactProvider
{
    private static readonly string[] Facts =
    {
        "Octopuses have three hearts and blue blood.",
        "Wombats produce cube-shaped poop.",
        "A group of flamingos is called a flamboyance.",
        "Sea otters hold hands while they sleep so they don't drift apart.",
        "Crows can recognize individual human faces.",
        "Starfish have no brain and no blood.",
        "Hummingbirds are the only birds that can fly backwards.",
        "A shrimp's heart is located in its head."
    };

    private readonly Random _random;

    public FactProvider(Random? random = null) => _random = random ?? Random.Shared;

    public static IReadOnlyList<string> All => Facts;

    public string GetRandomFact() => Facts[_random.Next(Facts.Length)];
}