using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PANSFootball.API.Data;
using PANSFootball.API.Models;

namespace PANSFootball.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccessRequestsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AccessRequestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRequest([FromBody] AccessRequest request)
    {
        request.Id = Guid.NewGuid();
        request.RequestedAt = DateTime.UtcNow;
        request.Status = "Pending";

        _context.AccessRequests.Add(request);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Request submitted. National DOS will review it." });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AccessRequest>>> GetPending()
    {
        return await _context.AccessRequests
            .Where(r => r.Status == "Pending")
            .ToListAsync();
    }

    [HttpPost("accessrequests/{id}/approve")]
    public async Task<IActionResult> ApproveAccess(Guid id)
    {
        var request = await _context.AccessRequests.FindAsync(id);
        if (request == null) return NotFound();

        request.Status = "Approved";
        var oneTimeKey = Guid.NewGuid().ToString("N")[..8].ToUpper();
        request.OneTimeKey = oneTimeKey;   // add this field to the model if missing

        _context.Notifications.Add(new Notification
        {
            Title = "Access Approved",
            Message = $"Committee member {request.FullName} approved. One-time key: {oneTimeKey}",
            TargetRole = "NationalDOS"
        });

        await _context.SaveChangesAsync();
        return Ok(new { message = "Approved", oneTimeKey });
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var request = await _context.AccessRequests.FindAsync(id);
        if (request == null)
            return NotFound();

        // Generate a simple one-time key
        var oneTimeKey = Guid.NewGuid().ToString("N")[..8].ToUpper();

        request.Status = "Approved";
        request.OneTimeKey = oneTimeKey;
        request.KeyExpiresAt = DateTime.UtcNow.AddHours(24);
        request.ReviewedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // In a real app we would send this key by email.
        // For now we return it so you can test.
        return Ok(new
        {
            message = "Approved. One-time key generated.",
            oneTimeKey = oneTimeKey,
            expires = request.KeyExpiresAt
        });
    }
}