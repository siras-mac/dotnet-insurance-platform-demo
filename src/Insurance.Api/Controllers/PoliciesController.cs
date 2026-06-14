using Insurance.Application.Features.Payments;
using Insurance.Application.Features.Policies;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers;

[ApiController]
[Route("api/policies")]
[Authorize]
public class PoliciesController : ControllerBase
{
    private readonly ISender _sender;

    public PoliciesController(ISender sender) => _sender = sender;

    /// <summary>List issued policies, optionally filtered by agent.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PolicyDto>>> GetAll([FromQuery] Guid? agentId)
        => Ok(await _sender.Send(new GetPoliciesQuery(agentId)));

    /// <summary>Issue a policy from an existing quote.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PolicyDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<PolicyDto>> Issue([FromBody] IssuePolicyCommand command)
    {
        var policy = await _sender.Send(command);
        return CreatedAtAction(nameof(GetAll), new { }, policy);
    }

    /// <summary>Pay a policy's premium (mock gateway). On success the policy is activated.</summary>
    [HttpPost("{id:guid}/payments")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaymentDto>> Pay(Guid id, [FromBody] ProcessPaymentRequest request)
        => Ok(await _sender.Send(new ProcessPaymentCommand(id, request.Method)));
}

/// <summary>Request body for paying a policy's premium.</summary>
public record ProcessPaymentRequest(string Method = "credit_card");
