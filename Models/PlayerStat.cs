namespace PANSFootball.API.Models;

public class PlayerStat
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public Player? Player { get; set; }

    public Guid StatDefinitionId { get; set; }
    public StatDefinition? StatDefinition { get; set; }

    public int Count { get; set; } = 0;                        // How many times this stat was recorded
    public int PointsEarned { get; set; } = 0;                 // Count * PointValue (auto-calculated)
    public DateTime LastUpdated { get; set; }
}