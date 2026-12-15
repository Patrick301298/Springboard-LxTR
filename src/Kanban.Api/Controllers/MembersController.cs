using Kanban.Application.Members;
using Kanban.Application.Members.AddMember;
using Kanban.Application.Members.ChangeMemberRole;
using Kanban.Application.Members.ListMembers;
using Kanban.Application.Members.RemoveMember;
using Kanban.Domain.Boards;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("boards/{boardId:guid}/members")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public sealed class MembersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MemberDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(Guid boardId, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new ListMembersQuery(boardId), cancellationToken));

    [HttpPost]
    [ProducesResponseType<MemberDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Add(
        Guid boardId, AddMemberRequest request, CancellationToken cancellationToken)
    {
        var member = await mediator.Send(
            new AddMemberCommand(boardId, request.Email, request.Role), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, member);
    }

    [HttpPatch("{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeRole(
        Guid boardId, Guid userId, ChangeMemberRoleRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new ChangeMemberRoleCommand(boardId, userId, request.Role), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remove(Guid boardId, Guid userId, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveMemberCommand(boardId, userId), cancellationToken);
        return NoContent();
    }
}

public sealed record AddMemberRequest(string Email, BoardRole Role);

public sealed record ChangeMemberRoleRequest(BoardRole Role);
