using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.RemoveCardLabel;

public sealed class RemoveCardLabelCommandHandler(ICardRepository cards) : IRequestHandler<RemoveCardLabelCommand>
{
    public async Task Handle(RemoveCardLabelCommand request, CancellationToken cancellationToken)
    {
        if (!await cards.RemoveLabelAsync(request.BoardId, request.CardId, request.LabelId, cancellationToken))
        {
            throw BoardErrors.CardNotFound();
        }
    }
}
