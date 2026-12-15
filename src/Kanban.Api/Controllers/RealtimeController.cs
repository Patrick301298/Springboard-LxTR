using Kanban.Application.Realtime.CreateTicket;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("realtime")]
public sealed class RealtimeController(IMediator mediator) : ControllerBase
{
    /// <summary>Ticket để mở kết nối tới <c>/hubs/board?access_token=...</c>.</summary>
    [HttpPost("ticket")]
    [ProducesResponseType<RealtimeTicketDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateTicket(CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new CreateRealtimeTicketCommand(), cancellationToken));
}
