using Insurance.Application.Features.Agents;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers;

[ApiController]
[Route("api/agents")]
[Authorize(Roles = "Admin")] // role-based access: agent listing is Admin-only
public class AgentsController : ControllerBase
{
    private readonly ISender _sender;

    public AgentsController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AgentDto>>> GetAll()
        => Ok(await _sender.Send(new GetAgentsQuery()));
}
