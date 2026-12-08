namespace AnimalFactTexter;

public class Fact
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public string Category { get; set; } = "";
    public DateTime? SeenAt { get; set; }   // null = not seen yet
}