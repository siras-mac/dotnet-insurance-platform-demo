using Insurance.Application.Features.Quotes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers;

[ApiController]
[Route("api/quotes")]
[Authorize] // any authenticated user (Admin or Agent)
public class QuotesController : ControllerBase
{
    private readonly ISender _sender;

    public QuotesController(ISender sender) => _sender = sender;

    /// <summary>List quotes, optionally filtered by agent.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<QuoteDto>>> GetAll([FromQuery] Guid? agentId)
        => Ok(await _sender.Send(new GetQuotesQuery(agentId)));

    /// <summary>Get a single quote by id.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<QuoteDto>> GetById(Guid id)
        => Ok(await _sender.Send(new GetQuoteByIdQuery(id)));

    /// <summary>Create a priced quote for a customer.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<QuoteDto>> Create([FromBody] CreateQuoteCommand command)
    {
        var quote = await _sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = quote.Id }, quote);
    }
}
