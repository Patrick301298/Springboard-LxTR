using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.UpdateCard;

public sealed class UpdateCardCommandHandler(ICardRepository cards) : IRequestHandler<UpdateCardCommand>
{
    public async Task Handle(UpdateCardCommand request, CancellationToken cancellationToken)
    {
        var updated = await cards.UpdateAsync(
            request.BoardId,
            request.CardId,
            Card.NormalizeTitle(request.Title),
            Card.NormalizeDescription(request.Description),
            request.DueDate,
            cancellationToken);

        if (!updated)
        {
            throw BoardErrors.CardNotFound();
        }
    }
}
