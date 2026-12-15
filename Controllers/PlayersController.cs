using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PANSFootball.API.Data;
using PANSFootball.API.Models;

namespace PANSFootball.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PlayersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
public async Task<IActionResult> GetPlayers()
{
    try
    {
        var list = await _context.Players.AsNoTracking().ToListAsync();
        return Ok(list);
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { message = ex.Message });
    }
}

public class CreatePlayerForm
{
    public string FullName { get; set; } = string.Empty;
    public string? MatricNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string Position { get; set; } = "ST";
    public int JerseyNumber { get; set; }
    public string? Institution { get; set; }
    public string? OwnerEmail { get; set; }
}

[HttpPost]
public async Task<IActionResult> CreatePlayer([FromForm] CreatePlayerForm form, IFormFile? photo)
{
    try
    {
        var player = new Player
        {
            Id = Guid.NewGuid(),
            FullName = form.FullName,
            MatricNumber = form.MatricNumber,
            PhoneNumber = form.PhoneNumber,
            Position = string.IsNullOrWhiteSpace(form.Position) ? "ST" : form.Position,
            JerseyNumber = form.JerseyNumber,
            Institution = form.Institution,
            OwnerEmail = form.OwnerEmail,
            TotalPoints = 0,
            CreatedAt = DateTime.UtcNow
        };

        if (photo != null && photo.Length > 0)
        {
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploads);
            var fileName = player.Id + ".jpg";
            var path = Path.Combine(uploads, fileName);
            await using var stream = System.IO.File.Create(path);
            await photo.CopyToAsync(stream);
            player.PhotoUrl = "/uploads/" + fileName;
        }

        _context.Players.Add(player);
        await _context.SaveChangesAsync();
        return Ok(player);
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { message = ex.Message });
    }
}

    [HttpPost("{id}/add-stat")]
    public async Task<IActionResult> AddStat(Guid id, [FromBody] StatRequest request)
    {
        var player = await _context.Players.FindAsync(id);
        if (player == null) return NotFound();

        int points = request.StatName switch
        {
            "Clean Sheet" => 3,
            "Assist" => 3,
            "Goal" => 4,
            "Individual Match Award" => 3,
            "Individual Tournament Award" => 5,
            "Title Win (Pans League)" => 10,
            "GK Clean Sheet" => 4,
            "GK Assist" => 4,
            "GK Goal" => 5,
            "Yellow Card" => -2,
            "Red Card" => -3,
            "Defender Goal" => 5,
            "Defender Assist" => 4,
            "Title Win (Deans Cup)" => 15,
            "Player of the Tournament" => 10,
            _ => 0
        };

        player.TotalPoints += points;
        if (player.TotalPoints < 0) player.TotalPoints = 0;

        // SAVE FIRST — this is the important line
        await _context.SaveChangesAsync();

        // Notification after save (optional)
        _context.Notifications.Add(new Notification
        {
            Title = "Stat Added",
            Message = $"{player.FullName} received '{request.StatName}' ({points} pts). New total: {player.TotalPoints}",
            TargetRole = "NationalDOS"
        });
        await _context.SaveChangesAsync();

        return Ok(new { player.TotalPoints, pointsAdded = points });
    }

    [HttpPost("{id}/points")]
    public async Task<IActionResult> UpdatePoints(Guid id, [FromBody] PointChangeDto dto)
    {
        var player = await _context.Players.FindAsync(id);
        if (player == null) return NotFound();

        player.TotalPoints += dto.Change;
        if (player.TotalPoints < 0) player.TotalPoints = 0;

        await _context.SaveChangesAsync();   // must be here

        return Ok(player);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlayer(Guid id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player == null) return NotFound();
        _context.Players.Remove(player);
        await _context.SaveChangesAsync();
        return Ok();
    }

    public class PointChangeDto
    {
        public int Change { get; set; }
    }

    public class StatRequest
    {
        public string StatName { get; set; } = string.Empty;
    }
}