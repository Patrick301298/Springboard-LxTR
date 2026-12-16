using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.DeleteCard;

public sealed class DeleteCardCommandHandler(
    ICardRepository cards,
    IActivityRepository activities) : IRequestHandler<DeleteCardCommand>
{
    public async Task Handle(DeleteCardCommand request, CancellationToken cancellationToken)
    {
        var card = await cards.FindContentAsync(request.BoardId, request.CardId, cancellationToken);

        if (card is null || !await cards.DeleteAsync(request.BoardId, request.CardId, cancellationToken))
        {
            throw BoardErrors.CardNotFound();
        }

        await activities.AddAsync(request.BoardId, new CardDeleted(request.CardId, card.Title), cancellationToken);
    }
}
