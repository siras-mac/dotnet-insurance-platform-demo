using Insurance.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Features.Agents;

public record AgentDto(Guid Id, string Code, string FullName, string Email, string Phone, bool IsActive);

public record GetAgentsQuery : IRequest<IReadOnlyList<AgentDto>>;

public class GetAgentsQueryHandler : IRequestHandler<GetAgentsQuery, IReadOnlyList<AgentDto>>
{
    private readonly IApplicationDbContext _db;

    public GetAgentsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<AgentDto>> Handle(GetAgentsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Agents
            .AsNoTracking()
            .OrderBy(a => a.Code)
            .Select(a => new AgentDto(a.Id, a.Code, a.FullName, a.Email, a.Phone, a.IsActive))
            .ToListAsync(cancellationToken);
    }
}
