using Kanban.Application.Boards;
using Kanban.Application.Boards.CreateBoard;
using Kanban.Application.Boards.DeleteBoard;
using Kanban.Application.Boards.GetBoard;
using Kanban.Application.Boards.ListBoards;
using Kanban.Application.Boards.RenameBoard;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("boards")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public sealed class BoardsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<BoardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new ListBoardsQuery(), cancellationToken));

    [HttpPost]
    [ProducesResponseType<BoardDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateBoardCommand command, CancellationToken cancellationToken)
    {
        var board = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { boardId = board.Id }, board);
    }

    [HttpGet("{boardId:guid}")]
    [ProducesResponseType<BoardDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid boardId, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetBoardQuery(boardId), cancellationToken));

    [HttpPatch("{boardId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Rename(
        Guid boardId, RenameBoardRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new RenameBoardCommand(boardId, request.Name), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{boardId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid boardId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteBoardCommand(boardId), cancellationToken);
        return NoContent();
    }
}

/// <summary>Body của PATCH, không có BoardId vì id lấy từ route.</summary>
public sealed record RenameBoardRequest(string Name);
