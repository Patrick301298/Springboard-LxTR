using Kanban.Application.Lists;
using Kanban.Application.Lists.CreateList;
using Kanban.Application.Lists.DeleteList;
using Kanban.Application.Lists.RenameList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("boards/{boardId:guid}/lists")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public sealed class ListsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ListDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        Guid boardId, ListRequest request, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new CreateListCommand(boardId, request.Name), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, list);
    }

    [HttpPatch("{listId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Rename(
        Guid boardId, Guid listId, ListRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new RenameListCommand(boardId, listId, request.Name), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{listId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid boardId, Guid listId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteListCommand(boardId, listId), cancellationToken);
        return NoContent();
    }
}

public sealed record ListRequest(string Name);
