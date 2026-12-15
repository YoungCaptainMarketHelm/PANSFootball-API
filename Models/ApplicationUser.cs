using Microsoft.AspNetCore.Identity;

namespace PANSFootball.API.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? MatricNumber { get; set; }
    public string? Institution { get; set; }
    public string RoleType { get; set; } = "LocalDOS"; // LocalDOS, Committee, NationalDOS, SuperAdmin
    public bool IsApproved { get; set; } = false;
    public Guid? ChapterId { get; set; }
    public DateTime CreatedAt { get; set; }
}