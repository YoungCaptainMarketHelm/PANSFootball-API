namespace PANSFootball.API.Models;

public class StatDefinition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;           // e.g. "Goal", "Assist", "Clean Sheet", "Yellow Card"
    public int PointValue { get; set; }                        // +5, +3, -1, etc.
    public bool IsNegative { get; set; } = false;
    public string Category { get; set; } = "General";          // Friendly, DeansCup, VCCup, IndividualAward, etc.
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}