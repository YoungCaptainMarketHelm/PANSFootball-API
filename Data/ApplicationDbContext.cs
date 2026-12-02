using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PANSFootball.API.Models;
using System.Reflection.Emit;

namespace PANSFootball.API.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(warnings =>
            warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    public DbSet<Chapter> Chapters { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<StatDefinition> StatDefinitions { get; set; }
    public DbSet<PlayerStat> PlayerStats { get; set; }
    public DbSet<AccessRequest> AccessRequests { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<AppSetting> AppSettings { get; set; }
    public DbSet<GameEvent> GameEvents { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Static seed data (no Guid.NewGuid() or DateTime.UtcNow)
        builder.Entity<StatDefinition>().HasData(
            new StatDefinition
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Goal",
                PointValue = 5,
                Category = "General",
                IsNegative = false,
                IsActive = true
            },
            new StatDefinition
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Assist",
                PointValue = 3,
                Category = "General",
                IsNegative = false,
                IsActive = true
            },
            new StatDefinition
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Clean Sheet",
                PointValue = 4,
                Category = "General",
                IsNegative = false,
                IsActive = true
            },
            new StatDefinition
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Yellow Card",
                PointValue = -1,
                Category = "General",
                IsNegative = true,
                IsActive = true
            },
            new StatDefinition
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                Name = "Red Card",
                PointValue = -3,
                Category = "General",
                IsNegative = true,
                IsActive = true
            },
            new StatDefinition
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                Name = "Man of the Match",
                PointValue = 6,
                Category = "IndividualAward",
                IsNegative = false,
                IsActive = true
            }
        );
    }
}