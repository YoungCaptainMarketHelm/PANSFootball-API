using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PANSFootball.API.Data;
using PANSFootball.API.Models;

namespace PANSFootball.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public EventsController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _context.GameEvents.OrderBy(e => e.EventDate).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(GameEvent ev)
    {
        ev.Id = Guid.NewGuid();
        _context.GameEvents.Add(ev);
        await _context.SaveChangesAsync();
        return Ok(ev);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, GameEvent input)
    {
        var ev = await _context.GameEvents.FindAsync(id);
        if (ev == null) return NotFound();
        ev.Name = input.Name;
        ev.EventDate = input.EventDate;
        ev.Rules = input.Rules;
        ev.QualifiedTeams = input.QualifiedTeams;
        ev.IsActive = input.IsActive;
        await _context.SaveChangesAsync();
        return Ok(ev);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ev = await _context.GameEvents.FindAsync(id);
        if (ev == null) return NotFound();
        _context.GameEvents.Remove(ev);
        await _context.SaveChangesAsync();
        return Ok();
    }
}