namespace PANSFootball.API.Models;

public class AccessRequest
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string MatricNumber { get; set; } = string.Empty;
    public string Institution { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PositionInCommittee { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";            // Pending, Approved, Rejected
    public string? OneTimeKey { get; set; }
    public DateTime? KeyExpiresAt { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
}