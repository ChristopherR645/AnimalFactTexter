namespace AnimalFactTexter;

public interface IMessageSender
{
    Task SendAsync(string message);
}

public class NtfySender : IMessageSender
{
    private static readonly HttpClient Http = new();
    private readonly string _topic;

    public NtfySender(string topic) => _topic = topic;

    public async Task SendAsync(string message)
    {
        var response = await Http.PostAsync($"https://ntfy.sh/{_topic}", new StringContent(message));
        response.EnsureSuccessStatusCode();
    }
}