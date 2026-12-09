using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PANSFootball.API.Data;
using PANSFootball.API.Models;

namespace PANSFootball.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public SettingsController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var s = await _context.AppSettings.FirstOrDefaultAsync();
        if (s == null)
        {
            s = new AppSetting { Id = 1, RevealStage = "none", WeekStart = DateTime.UtcNow };
            _context.AppSettings.Add(s);
            await _context.SaveChangesAsync();
        }
        return Ok(new { s.RevealStage });
    }

    [HttpPost("reveal")]
    public async Task<IActionResult> SetReveal([FromBody] RevealDto dto)
    {
        var s = await _context.AppSettings.FirstOrDefaultAsync() ?? new AppSetting { Id = 1 };
        if (s.WeekStart == default) { _context.AppSettings.Add(s); }
        s.RevealStage = dto.Stage;
        await _context.SaveChangesAsync();
        return Ok(s);
    }
}

public class RevealDto { public string Stage { get; set; } = "none"; }