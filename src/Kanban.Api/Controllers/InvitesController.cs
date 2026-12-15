using Kanban.Application.Invites;
using Kanban.Application.Invites.AcceptInvite;
using Kanban.Application.Invites.PreviewInvite;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

/// <summary>Dành cho người nhận được link. Phải đăng nhập, nhưng chưa cần là thành viên.</summary>
[ApiController]
[Route("invites/{token}")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public sealed class InvitesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<InvitePreviewDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Preview(string token, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new PreviewInviteQuery(token), cancellationToken));

    [HttpPost("accept")]
    [ProducesResponseType<AcceptInviteResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Accept(string token, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new AcceptInviteCommand(token), cancellationToken));
}
