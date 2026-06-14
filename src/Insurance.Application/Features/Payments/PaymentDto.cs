using Insurance.Domain.Entities;

namespace Insurance.Application.Features.Payments;

/// <summary>Read model for a premium payment.</summary>
public record PaymentDto(
    Guid Id,
    Guid PolicyId,
    decimal Amount,
    string Status,
    string Method,
    string? GatewayReference,
    DateTime? ProcessedAtUtc)
{
    public static PaymentDto FromEntity(Payment p) => new(
        p.Id,
        p.PolicyId,
        p.Amount,
        p.Status.ToString(),
        p.Method,
        p.GatewayReference,
        p.ProcessedAtUtc);
}
