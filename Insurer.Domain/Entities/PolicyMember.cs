namespace Insurer.Domain.Entities;

public class PolicyMember
{
    public int Id { get; set; }
    public int PolicyId { get; set; }
    public required string FullName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Relationship { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime CreatedAt { get; set; }

    public Policy? Policy { get; set; }
}

