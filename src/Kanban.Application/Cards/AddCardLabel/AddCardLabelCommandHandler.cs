using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.AddCardLabel;

public sealed class AddCardLabelCommandHandler(
    ICardRepository cards,
    ILabelRepository labels,
    IActivityRepository activities) : IRequestHandler<AddCardLabelCommand>
{
    public async Task Handle(AddCardLabelCommand request, CancellationToken cancellationToken)
    {
        switch (await cards.AddLabelAsync(request.BoardId, request.CardId, request.LabelId, cancellationToken))
        {
            case CardLinkOutcome.CardNotFound:
                throw BoardErrors.CardNotFound();
            case CardLinkOutcome.TargetNotFound:
                throw BoardErrors.LabelNotFound();
            case CardLinkOutcome.AlreadyLinked:
                return;
        }

        var card = await cards.FindContentAsync(request.BoardId, request.CardId, cancellationToken)
            ?? throw BoardErrors.CardNotFound();
        var label = await labels.FindAsync(request.BoardId, request.LabelId, cancellationToken)
            ?? throw BoardErrors.LabelNotFound();
        await activities.AddAsync(
            request.BoardId, new CardLabelAdded(request.CardId, card.Title, label.Name), cancellationToken);
    }
}
