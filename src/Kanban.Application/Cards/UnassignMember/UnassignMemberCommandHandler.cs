using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.UnassignMember;

public sealed class UnassignMemberCommandHandler(ICardRepository cards) : IRequestHandler<UnassignMemberCommand>
{
    public async Task Handle(UnassignMemberCommand request, CancellationToken cancellationToken)
    {
        if (!await cards.UnassignAsync(request.BoardId, request.CardId, request.UserId, cancellationToken))
        {
            throw BoardErrors.CardNotFound();
        }
    }
}
