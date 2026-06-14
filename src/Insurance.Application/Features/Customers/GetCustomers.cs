using Insurance.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Features.Customers;

public record CustomerDto(Guid Id, string FullName, string Email, string Phone, Guid AgentId, string AgentName);

/// <summary>Lists customers (used by the React client to pick a customer for a quote).</summary>
public record GetCustomersQuery(Guid? AgentId = null) : IRequest<IReadOnlyList<CustomerDto>>;

public class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>>
{
    private readonly IApplicationDbContext _db;

    public GetCustomersQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Customers.Include(c => c.Agent).AsNoTracking().AsQueryable();

        if (request.AgentId is { } agentId)
            query = query.Where(c => c.AgentId == agentId);

        return await query
            .OrderBy(c => c.FullName)
            .Select(c => new CustomerDto(
                c.Id, c.FullName, c.Email, c.Phone, c.AgentId, c.Agent!.FullName))
            .ToListAsync(cancellationToken);
    }
}
