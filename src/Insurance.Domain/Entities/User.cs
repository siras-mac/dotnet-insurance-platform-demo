using Insurance.Domain.Common;
using Insurance.Domain.Enums;

namespace Insurance.Domain.Entities;

/// <summary>
/// A login identity. In a real platform this would be backed by an identity provider;
/// here it is a simple credential record used to demonstrate JWT + role-based access.
/// </summary>
public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    /// <summary>BCrypt hash — never store plaintext passwords.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    /// <summary>Set when the user is an agent, linking the login to an <see cref="Agent"/> profile.</summary>
    public Guid? AgentId { get; set; }
    public Agent? Agent { get; set; }
}
