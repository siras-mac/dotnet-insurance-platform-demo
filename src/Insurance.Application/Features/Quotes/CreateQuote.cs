using FluentValidation;
using Insurance.Application.Common.Exceptions;
using Insurance.Application.Common.Interfaces;
using Insurance.Domain.Entities;
using Insurance.Domain.Enums;
using Insurance.Domain.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Features.Quotes;

/// <summary>
/// Produces a priced quote for a customer. The owning agent is derived from the
/// customer record, and the premium is computed by the domain's PremiumCalculator.
/// </summary>
public record CreateQuoteCommand(
    Guid CustomerId,
    InsuranceProductType ProductType,
    decimal CoverageAmount,
    int DurationMonths,
    decimal RiskFactor = 1.0m) : IRequest<QuoteDto>;

public class CreateQuoteCommandValidator : AbstractValidator<CreateQuoteCommand>
{
    public CreateQuoteCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.ProductType).IsInEnum();
        RuleFor(x => x.CoverageAmount).GreaterThan(0).LessThanOrEqualTo(50_000_000m);
        RuleFor(x => x.DurationMonths).InclusiveBetween(1, 360);
        RuleFor(x => x.RiskFactor).InclusiveBetween(0.1m, 5.0m);
    }
}

public class CreateQuoteCommandHandler : IRequestHandler<CreateQuoteCommand, QuoteDto>
{
    private readonly IApplicationDbContext _db;

    public CreateQuoteCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<QuoteDto> Handle(CreateQuoteCommand request, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers
            .Include(c => c.Agent)
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), request.CustomerId);

        var premium = PremiumCalculator.Calculate(
            request.ProductType, request.CoverageAmount, request.DurationMonths, request.RiskFactor);

        var quote = new Quote
        {
            QuoteNumber = $"QT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            CustomerId = customer.Id,
            Customer = customer,
            AgentId = customer.AgentId,
            Agent = customer.Agent,
            ProductType = request.ProductType,
            CoverageAmount = request.CoverageAmount,
            DurationMonths = request.DurationMonths,
            RiskFactor = request.RiskFactor,
            Premium = premium,
            Status = QuoteStatus.Quoted,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(30)
        };

        _db.Quotes.Add(quote);
        await _db.SaveChangesAsync(cancellationToken);

        return QuoteDto.FromEntity(quote);
    }
}
