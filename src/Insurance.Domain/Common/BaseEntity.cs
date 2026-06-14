namespace Insurance.Domain.Common;

/// <summary>
/// Base type for every persisted entity. Provides a surrogate key and audit timestamps
/// so the rest of the domain never has to re-declare them.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
