namespace PANSFootball.API.Models;

public class Player
{
    public Guid Id { get; set; }
    public Guid? ChapterId { get; set; }          // Made optional
    public Chapter? Chapter { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string? MatricNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? PhotoUrl { get; set; }
    public string Position { get; set; } = string.Empty;
    public int JerseyNumber { get; set; }

    public int TotalPoints { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int WeeklyPoints { get; set; } = 0;
    public string? Institution { get; set; }
    public string? OwnerEmail { get; set; }
}