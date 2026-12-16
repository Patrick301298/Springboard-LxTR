using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.RemoveCardLabel;

public sealed class RemoveCardLabelCommandHandler(
    ICardRepository cards,
    ILabelRepository labels,
    IActivityRepository activities) : IRequestHandler<RemoveCardLabelCommand>
{
    public async Task Handle(RemoveCardLabelCommand request, CancellationToken cancellationToken)
    {
        switch (await cards.RemoveLabelAsync(request.BoardId, request.CardId, request.LabelId, cancellationToken))
        {
            case CardUnlinkOutcome.CardNotFound:
                throw BoardErrors.CardNotFound();
            case CardUnlinkOutcome.NotLinked:
                return;
        }

        var card = await cards.FindContentAsync(request.BoardId, request.CardId, cancellationToken)
            ?? throw BoardErrors.CardNotFound();
        var label = await labels.FindAsync(request.BoardId, request.LabelId, cancellationToken)
            ?? throw BoardErrors.LabelNotFound();
        await activities.AddAsync(
            request.BoardId, new CardLabelRemoved(request.CardId, card.Title, label.Name), cancellationToken);
    }
}
