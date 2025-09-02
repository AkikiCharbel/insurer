namespace Insurer.Domain.Entities;

public class Policy
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime EffectiveDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public Guid PolicyType { get; set; }

    public ICollection<PolicyMember> Members { get; set; } = new List<PolicyMember>();
    public ICollection<SubmittedClaim> Claims { get; set; } = new List<SubmittedClaim>();
}

