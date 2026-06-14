using Insurance.Domain.Common;

namespace Insurance.Domain.Entities;

/// <summary>
/// An insurance agent who owns customers, produces quotes and issues policies.
/// Mirrors the "Agent Portal" domain from the inspiration projects.
/// </summary>
public class Agent : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
    public ICollection<Policy> Policies { get; set; } = new List<Policy>();
}
