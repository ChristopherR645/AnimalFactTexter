using AnimalFactTexter;
using Microsoft.EntityFrameworkCore;

var connectionString = Required("SQL_CONNECTION_STRING");
var topic = Required("NTFY_TOPIC");

var options = new DbContextOptionsBuilder<AnimalFactsContext>()
    .UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(
        maxRetryCount: 5,
        maxRetryDelay: TimeSpan.FromSeconds(30),
        errorNumbersToAdd: null))
    .Options;

await using var db = new AnimalFactsContext(options);
var service = new FactService(new SqlFactStore(db));

var fact = await service.GetNextFactAsync();
var message = $"Animal fact: {fact}";

IMessageSender sender = new NtfySender(topic);
await sender.SendAsync(message);
Console.WriteLine($"Sent: {message}");

static string Required(string name) =>
    Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
        ? value
        : throw new InvalidOperationException($"Missing environment variable: {name}");