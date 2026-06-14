using Insurance.Application.Common.Exceptions;
using Insurance.Application.Common.Interfaces;
using Insurance.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Features.Quotes;

public record GetQuoteByIdQuery(Guid Id) : IRequest<QuoteDto>;

public class GetQuoteByIdQueryHandler : IRequestHandler<GetQuoteByIdQuery, QuoteDto>
{
    private readonly IApplicationDbContext _db;

    public GetQuoteByIdQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<QuoteDto> Handle(GetQuoteByIdQuery request, CancellationToken cancellationToken)
    {
        var quote = await _db.Quotes
            .Include(q => q.Customer)
            .Include(q => q.Agent)
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Quote), request.Id);

        return QuoteDto.FromEntity(quote);
    }
}
