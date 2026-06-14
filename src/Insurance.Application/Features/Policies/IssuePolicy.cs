using FluentValidation;
using Insurance.Application.Common.Exceptions;
using Insurance.Application.Common.Interfaces;
using Insurance.Domain.Entities;
using Insurance.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Features.Policies;

/// <summary>
/// Converts an accepted/valid quote into an issued policy in the PendingPayment state.
/// The policy becomes Active once a payment succeeds (see ProcessPayment).
/// </summary>
public record IssuePolicyCommand(Guid QuoteId) : IRequest<PolicyDto>;

public class IssuePolicyCommandValidator : AbstractValidator<IssuePolicyCommand>
{
    public IssuePolicyCommandValidator() => RuleFor(x => x.QuoteId).NotEmpty();
}

public class IssuePolicyCommandHandler : IRequestHandler<IssuePolicyCommand, PolicyDto>
{
    private readonly IApplicationDbContext _db;

    public IssuePolicyCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<PolicyDto> Handle(IssuePolicyCommand request, CancellationToken cancellationToken)
    {
        var quote = await _db.Quotes
            .Include(q => q.Customer)
            .Include(q => q.Agent)
            .FirstOrDefaultAsync(q => q.Id == request.QuoteId, cancellationToken)
            ?? throw new NotFoundException(nameof(Quote), request.QuoteId);

        if (quote.Status is QuoteStatus.Expired || quote.ExpiresAtUtc < DateTime.UtcNow)
            throw new ConflictException("Quote has expired and can no longer be issued.");

        if (quote.Status == QuoteStatus.Accepted)
            throw new ConflictException("Quote has already been issued as a policy.");

        var start = DateTime.UtcNow;
        var policy = new Policy
        {
            PolicyNumber = $"POL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            QuoteId = quote.Id,
            CustomerId = quote.CustomerId,
            Customer = quote.Customer,
            AgentId = quote.AgentId,
            Agent = quote.Agent,
            ProductType = quote.ProductType,
            CoverageAmount = quote.CoverageAmount,
            Premium = quote.Premium,
            Status = PolicyStatus.PendingPayment,
            StartDateUtc = start,
            EndDateUtc = start.AddMonths(quote.DurationMonths)
        };

        quote.Status = QuoteStatus.Accepted;
        quote.UpdatedAtUtc = DateTime.UtcNow;

        _db.Policies.Add(policy);
        await _db.SaveChangesAsync(cancellationToken);

        return PolicyDto.FromEntity(policy);
    }
}
