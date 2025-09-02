namespace Insurer.Domain.Entities;

public enum ClaimStatus
{
    Submitted = 0,
    Approved = 1,
    Rejected = 2
}

public class SubmittedClaim
{
    public int Id { get; set; }
    public int PolicyId { get; set; }
    public int? PolicyMemberId { get; set; }
    public DateTime ClaimDate { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public ClaimStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public Policy? Policy { get; set; }
    public PolicyMember? PolicyMember { get; set; }
}

