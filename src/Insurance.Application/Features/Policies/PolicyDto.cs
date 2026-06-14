using Insurance.Domain.Entities;

namespace Insurance.Application.Features.Policies;

/// <summary>Read model for an issued policy.</summary>
public record PolicyDto(
    Guid Id,
    string PolicyNumber,
    Guid QuoteId,
    Guid CustomerId,
    string CustomerName,
    Guid AgentId,
    string AgentName,
    string ProductType,
    decimal CoverageAmount,
    decimal Premium,
    string Status,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime IssuedAtUtc)
{
    public static PolicyDto FromEntity(Policy p) => new(
        p.Id,
        p.PolicyNumber,
        p.QuoteId,
        p.CustomerId,
        p.Customer?.FullName ?? string.Empty,
        p.AgentId,
        p.Agent?.FullName ?? string.Empty,
        p.ProductType.ToString(),
        p.CoverageAmount,
        p.Premium,
        p.Status.ToString(),
        p.StartDateUtc,
        p.EndDateUtc,
        p.IssuedAtUtc);
}
