using Insurance.Domain.Common;

namespace Insurance.Domain.Entities;

/// <summary>A policyholder, owned by the agent who onboarded them.</summary>
public class Customer : BaseEntity
{
    public string FullName { get; set; } = string.Empty;

    public string NationalId { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public Guid AgentId { get; set; }
    public Agent? Agent { get; set; }
}
