namespace PANSFootball.API.Models;

public class AppSetting
{
    public int Id { get; set; } = 1;
    public string RevealStage { get; set; } = "none"; // none, top10, top5, top3, winner
    public DateTime WeekStart { get; set; } = DateTime.UtcNow;
}

public class GameEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Rules { get; set; } = string.Empty;
    public string QualifiedTeams { get; set; } = string.Empty;
    public bool IsActive { get; set; } = false;
}