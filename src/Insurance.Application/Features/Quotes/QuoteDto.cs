using Insurance.Domain.Entities;

namespace Insurance.Application.Features.Quotes;

/// <summary>Read model for a quote, flattened for API responses.</summary>
public record QuoteDto(
    Guid Id,
    string QuoteNumber,
    Guid CustomerId,
    string CustomerName,
    Guid AgentId,
    string AgentName,
    string ProductType,
    decimal CoverageAmount,
    int DurationMonths,
    decimal RiskFactor,
    decimal Premium,
    string Status,
    DateTime ExpiresAtUtc,
    DateTime CreatedAtUtc)
{
    public static QuoteDto FromEntity(Quote q) => new(
        q.Id,
        q.QuoteNumber,
        q.CustomerId,
        q.Customer?.FullName ?? string.Empty,
        q.AgentId,
        q.Agent?.FullName ?? string.Empty,
        q.ProductType.ToString(),
        q.CoverageAmount,
        q.DurationMonths,
        q.RiskFactor,
        q.Premium,
        q.Status.ToString(),
        q.ExpiresAtUtc,
        q.CreatedAtUtc);
}
