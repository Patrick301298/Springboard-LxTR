using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.AddCardLabel;

public sealed class AddCardLabelCommandHandler(ICardRepository cards) : IRequestHandler<AddCardLabelCommand>
{
    public async Task Handle(AddCardLabelCommand request, CancellationToken cancellationToken)
    {
        switch (await cards.AddLabelAsync(request.BoardId, request.CardId, request.LabelId, cancellationToken))
        {
            case CardLinkOutcome.CardNotFound:
                throw BoardErrors.CardNotFound();
            case CardLinkOutcome.TargetNotFound:
                throw BoardErrors.LabelNotFound();
        }
    }
}
