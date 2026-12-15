using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.CreateCard;

public sealed class CreateCardCommandHandler(ICardRepository cards) : IRequestHandler<CreateCardCommand, CardDto>
{
    public async Task<CardDto> Handle(CreateCardCommand request, CancellationToken cancellationToken)
    {
        var card = await cards.AppendAsync(
            request.BoardId,
            request.ListId,
            position => Card.Create(request.ListId, request.Title, request.Description, position, request.DueDate),
            cancellationToken) ?? throw BoardErrors.ListNotFound();

        return new CardDto(
            card.Id, card.ListId, card.Title, card.Description, card.Position, card.DueDate, card.Version, [], []);
    }
}
