namespace PANSFootball.API.Models;

public class Chapter
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;          // e.g. "UNIJOS Chapter"
    public string Institution { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public Guid LocalDosUserId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public List<Player> Players { get; set; } = new();
}