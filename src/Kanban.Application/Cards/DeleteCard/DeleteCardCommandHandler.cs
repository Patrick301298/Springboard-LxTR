using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.DeleteCard;

public sealed class DeleteCardCommandHandler(ICardRepository cards) : IRequestHandler<DeleteCardCommand>
{
    public async Task Handle(DeleteCardCommand request, CancellationToken cancellationToken)
    {
        if (!await cards.DeleteAsync(request.BoardId, request.CardId, cancellationToken))
        {
            throw BoardErrors.CardNotFound();
        }
    }
}
