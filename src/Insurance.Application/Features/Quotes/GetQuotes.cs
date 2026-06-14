using Insurance.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Features.Quotes;

/// <summary>Lists quotes, newest first, optionally filtered by agent.</summary>
public record GetQuotesQuery(Guid? AgentId = null) : IRequest<IReadOnlyList<QuoteDto>>;

public class GetQuotesQueryHandler : IRequestHandler<GetQuotesQuery, IReadOnlyList<QuoteDto>>
{
    private readonly IApplicationDbContext _db;

    public GetQuotesQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<QuoteDto>> Handle(GetQuotesQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Quotes
            .Include(q => q.Customer)
            .Include(q => q.Agent)
            .AsNoTracking()
            .AsQueryable();

        if (request.AgentId is { } agentId)
            query = query.Where(q => q.AgentId == agentId);

        var quotes = await query
            .OrderByDescending(q => q.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return quotes.Select(QuoteDto.FromEntity).ToList();
    }
}
