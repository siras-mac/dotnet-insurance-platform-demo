using Insurance.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Features.Policies;

/// <summary>Lists issued policies, newest first, optionally filtered by agent.</summary>
public record GetPoliciesQuery(Guid? AgentId = null) : IRequest<IReadOnlyList<PolicyDto>>;

public class GetPoliciesQueryHandler : IRequestHandler<GetPoliciesQuery, IReadOnlyList<PolicyDto>>
{
    private readonly IApplicationDbContext _db;

    public GetPoliciesQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<PolicyDto>> Handle(GetPoliciesQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Policies
            .Include(p => p.Customer)
            .Include(p => p.Agent)
            .AsNoTracking()
            .AsQueryable();

        if (request.AgentId is { } agentId)
            query = query.Where(p => p.AgentId == agentId);

        var policies = await query
            .OrderByDescending(p => p.IssuedAtUtc)
            .ToListAsync(cancellationToken);

        return policies.Select(PolicyDto.FromEntity).ToList();
    }
}
