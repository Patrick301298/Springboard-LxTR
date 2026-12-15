using Kanban.Application.Invites;
using Kanban.Application.Invites.CreateInvite;
using Kanban.Application.Invites.DeleteInvite;
using Kanban.Application.Invites.GetInvite;
using Kanban.Domain.Boards;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

/// <summary>Chủ board quản lý link mời.</summary>
[ApiController]
[Route("boards/{boardId:guid}/invite")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public sealed class BoardInviteController(IMediator mediator) : ControllerBase
{
    /// <response code="204">Board chưa có link, hoặc link đã hết hạn.</response>
    [HttpGet]
    [ProducesResponseType<InviteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Get(Guid boardId, CancellationToken cancellationToken) =>
        await mediator.Send(new GetInviteQuery(boardId), cancellationToken) is { } invite ? Ok(invite) : NoContent();

    [HttpPost]
    [ProducesResponseType<InviteDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        Guid boardId, CreateInviteRequest request, CancellationToken cancellationToken) =>
        StatusCode(
            StatusCodes.Status201Created,
            await mediator.Send(new CreateInviteCommand(boardId, request.Role), cancellationToken));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid boardId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteInviteCommand(boardId), cancellationToken);
        return NoContent();
    }
}

public sealed record CreateInviteRequest(BoardRole Role);
