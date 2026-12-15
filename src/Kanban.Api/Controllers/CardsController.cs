using Kanban.Application.Cards;
using Kanban.Application.Cards.CreateCard;
using Kanban.Application.Cards.DeleteCard;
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
        Guid boardId, Guid listId, CardRequest request, CancellationToken cancellationToken)
    {
        var card = await mediator.Send(
            new CreateCardCommand(boardId, listId, request.Title, request.Description), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, card);
    }

    // Route không có listId: card đổi list khi kéo thả, nhưng địa chỉ của nó thì không nên đổi.
    [HttpPut("cards/{cardId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid boardId, Guid cardId, CardRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new UpdateCardCommand(boardId, cardId, request.Title, request.Description), cancellationToken);
        return NoContent();
    }

    [HttpDelete("cards/{cardId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid boardId, Guid cardId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCardCommand(boardId, cardId), cancellationToken);
        return NoContent();
    }
}

public sealed record CardRequest(string Title, string? Description);
