using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.AssignMember;

public sealed class AssignMemberCommandHandler(ICardRepository cards) : IRequestHandler<AssignMemberCommand>
{
    public async Task Handle(AssignMemberCommand request, CancellationToken cancellationToken)
    {
        switch (await cards.AssignAsync(request.BoardId, request.CardId, request.UserId, cancellationToken))
        {
            case CardLinkOutcome.CardNotFound:
                throw BoardErrors.CardNotFound();
            case CardLinkOutcome.TargetNotFound:
                throw BoardErrors.MemberNotFound();
        }
    }
}
