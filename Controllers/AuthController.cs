using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PANSFootball.API.Data;
using PANSFootball.API.Models;
using System.Security.Claims;

namespace PANSFootball.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            MatricNumber = dto.MatricNumber,
            Institution = dto.Institution,
            RoleType = "LocalDOS",
            IsApproved = false,
            EmailConfirmed = dto.IsGoogleUser
        };

        IdentityResult result;
        if (dto.IsGoogleUser)
            result = await _userManager.CreateAsync(user);
        else
            result = await _userManager.CreateAsync(user, dto.Password);

        if (result.Succeeded)
        {
            _context.Notifications.Add(new Notification
            {
                Title = "New Local DOS Registration",
                Message = $"{user.FullName} from {user.Institution} is waiting for approval. Email: {user.Email}",
                TargetRole = "NationalDOS"
            });
            await _context.SaveChangesAsync();
            return Ok(new { message = "Registration successful. Waiting for approval." });
        }

        return BadRequest(result.Errors);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !user.IsApproved)
            return Unauthorized(new { message = "Invalid email or password, or account not yet approved" });

        var result = await _signInManager.PasswordSignInAsync(dto.Email, dto.Password, false, false);

        if (result.Succeeded)
        {
            return Ok(new
            {
                message = "Login successful",
                email = user.Email,
                institution = user.Institution,
                fullName = user.FullName,
                role = user.RoleType
            });
        }

        return Unauthorized(new { message = "Invalid email or password" });
    }


    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return Ok(new { message = "If the email exists, a reset link will be sent." });

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return Ok(new { message = "Reset token generated", token });
    }

    public class ForgotPasswordDto
    {
        public string Email { get; set; } = string.Empty;
    }

    [HttpPost("national-login")]
    public async Task<IActionResult> NationalLogin([FromBody] SecretKeyDto dto)
    {
        var configKey = _configuration["NationalDosSecretKey"];

        if (dto.SecretKey != configKey)
            return Unauthorized(new { message = "Invalid secret key" });

        var email = "nationaldos@pansfootball.ng";
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "National PANS DOS",
                RoleType = "NationalDOS",
                IsApproved = true,
                EmailConfirmed = true
            };
            await _userManager.CreateAsync(user, "NationalDos@2027!");
        }

        await _signInManager.SignInAsync(user, false);
        return Ok(new { message = "National DOS logged in", role = "NationalDOS" });
    }

    [HttpGet("google-login")]
    public IActionResult GoogleLogin()
    {
        var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", "/api/auth/google-callback");
        return Challenge(properties, "Google");
    }

    [HttpGet("google-callback")]
    public async Task<IActionResult> GoogleCallback()
    {
        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null)
            return Redirect("https://pans-football.vercel.app/login");

        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return Redirect("https://pans-football.vercel.app/login");

        var user = await _userManager.FindByEmailAsync(email);

        if (user != null)
        {
            if (!user.IsApproved)
            {
                return Redirect("https://pans-football.vercel.app/login?message=waiting-approval");
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return Redirect("https://pans-football.vercel.app/dashboard");
        }

        // New user → go to registration with email pre-filled
        return Redirect($"https://pans-football.vercel.app/register?email={Uri.EscapeDataString(email)}&google=true");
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

    [HttpGet("pending-users")]
    public IActionResult GetPendingUsers()
    {
        var users = _userManager.Users
            .Where(u => u.RoleType == "LocalDOS" && u.IsApproved == false)
            .Select(u => new { u.Id, u.FullName, u.Email, u.Institution, u.MatricNumber })
            .ToList();
        return Ok(users);
    }

    [HttpPost("approve-user/{id}")]
    public async Task<IActionResult> ApproveUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        user.IsApproved = true;
        await _userManager.UpdateAsync(user);
        return Ok(new { message = "Approved" });
    }

    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotifications()
    {
        var notes = await _context.Notifications
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .ToListAsync();
        return Ok(notes);
    }

    [HttpPost("notifications")]
    public async Task<IActionResult> CreateNotification([FromBody] Notification note)
    {
        note.Id = Guid.NewGuid();
        note.CreatedAt = DateTime.UtcNow;
        _context.Notifications.Add(note);
        await _context.SaveChangesAsync();
        return Ok(note);
    }
    [HttpGet("local-dos")]
    public IActionResult GetLocalDos()
    {
        var users = _userManager.Users
            .Where(u => u.RoleType == "LocalDOS")
            .Select(u => new { u.Id, u.FullName, u.Email, u.Institution, u.IsApproved })
            .ToList();
        return Ok(users);
    }

    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        if (user.RoleType == "NationalDOS") return BadRequest(new { message = "Cannot delete National DOS" });
        await _userManager.DeleteAsync(user);
        return Ok(new { message = "Deleted" });
    }
}

public class RegisterDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? MatricNumber { get; set; }
    public string? Institution { get; set; }
    public bool IsGoogleUser { get; set; } = false;
}

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class SecretKeyDto
{
    public string SecretKey { get; set; } = string.Empty;
}