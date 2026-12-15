using Kanban.Application.Cards;
using Kanban.Application.Cards.AddCardLabel;
using Kanban.Application.Cards.AssignMember;
using Kanban.Application.Cards.CreateCard;
using Kanban.Application.Cards.DeleteCard;
using Kanban.Application.Cards.MoveCard;
using Kanban.Application.Cards.RemoveCardLabel;
using Kanban.Application.Cards.UnassignMember;
using Kanban.Application.Cards.UpdateCard;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("boards/{boardId:guid}")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public sealed class CardsController(IMediator mediator) : ControllerBase
{
    [HttpPost("lists/{listId:guid}/cards")]
    [ProducesResponseType<CardDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        Guid boardId, Guid listId, CreateCardRequest request, CancellationToken cancellationToken)
    {
        var card = await mediator.Send(
            new CreateCardCommand(boardId, listId, request.Title, request.Description, request.DueDate),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, card);
    }

    // Route không có listId: card đổi list khi kéo thả, nhưng địa chỉ của nó thì không nên đổi.
    [HttpPut("cards/{cardId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid boardId, Guid cardId, UpdateCardRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new UpdateCardCommand(
                boardId, cardId, request.Title, request.Description, request.DueDate, request.Version),
            cancellationToken);
        return NoContent();
    }

    /// <summary>Client gửi card đứng trên chỗ thả, server tính position. Trả về card với position mới.</summary>
    [HttpPost("cards/{cardId:guid}/move")]
    [ProducesResponseType<CardDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Move(
        Guid boardId, Guid cardId, MoveCardRequest request, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(
            new MoveCardCommand(boardId, cardId, request.ListId, request.PreviousCardId), cancellationToken));

    [HttpDelete("cards/{cardId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid boardId, Guid cardId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCardCommand(boardId, cardId), cancellationToken);
        return NoContent();
    }

    // Gắn và gỡ từng cái một thay vì gửi cả danh sách, để hai người cùng sửa một card không ghi đè nhau.
    [HttpPut("cards/{cardId:guid}/assignees/{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AssignMember(
        Guid boardId, Guid cardId, Guid userId, CancellationToken cancellationToken)
    {
        await mediator.Send(new AssignMemberCommand(boardId, cardId, userId), cancellationToken);
        return NoContent();
    }

    [HttpDelete("cards/{cardId:guid}/assignees/{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UnassignMember(
        Guid boardId, Guid cardId, Guid userId, CancellationToken cancellationToken)
    {
        await mediator.Send(new UnassignMemberCommand(boardId, cardId, userId), cancellationToken);
        return NoContent();
    }

    [HttpPut("cards/{cardId:guid}/labels/{labelId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddCardLabel(
        Guid boardId, Guid cardId, Guid labelId, CancellationToken cancellationToken)
    {
        await mediator.Send(new AddCardLabelCommand(boardId, cardId, labelId), cancellationToken);
        return NoContent();
    }

    [HttpDelete("cards/{cardId:guid}/labels/{labelId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveCardLabel(
        Guid boardId, Guid cardId, Guid labelId, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveCardLabelCommand(boardId, cardId, labelId), cancellationToken);
        return NoContent();
    }
}

public sealed record CreateCardRequest(string Title, string? Description, DateOnly? DueDate);

public sealed record UpdateCardRequest(string Title, string? Description, DateOnly? DueDate, int Version);

public sealed record MoveCardRequest(Guid ListId, Guid? PreviousCardId);
