using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.CreateCard;

public sealed class CreateCardCommandHandler(
    ICardRepository cards,
    IListRepository lists,
    IActivityRepository activities) : IRequestHandler<CreateCardCommand, CardDto>
{
    public async Task<CardDto> Handle(CreateCardCommand request, CancellationToken cancellationToken)
    {
        var card = await cards.AppendAsync(
            request.BoardId,
            request.ListId,
            position => Card.Create(request.ListId, request.Title, request.Description, position, request.DueDate),
            cancellationToken) ?? throw BoardErrors.ListNotFound();

        var list = await lists.FindNameAsync(request.BoardId, request.ListId, cancellationToken)
            ?? throw BoardErrors.ListNotFound();
        await activities.AddAsync(request.BoardId, new CardCreated(card.Id, card.Title, list), cancellationToken);

        return new CardDto(
            card.Id, card.ListId, card.Title, card.Description, card.Position, card.DueDate, card.Version, [], []);
    }
}
