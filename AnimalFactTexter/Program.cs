using AnimalFactTexter;

var message = $"Animal fact: {new FactProvider().GetRandomFact()}";

IMessageSender sender = new NtfySender(Required("NTFY_TOPIC"));
await sender.SendAsync(message);
Console.WriteLine($"Sent: {message}");

static string Required(string name) =>
    Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
        ? value
        : throw new InvalidOperationException($"Missing environment variable: {name}");