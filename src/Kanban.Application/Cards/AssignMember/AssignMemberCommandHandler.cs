using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.AssignMember;

public sealed class AssignMemberCommandHandler(
    ICardRepository cards,
    IMemberRepository members,
    IActivityRepository activities) : IRequestHandler<AssignMemberCommand>
{
    public async Task Handle(AssignMemberCommand request, CancellationToken cancellationToken)
    {
        switch (await cards.AssignAsync(request.BoardId, request.CardId, request.UserId, cancellationToken))
        {
            case CardLinkOutcome.CardNotFound:
                throw BoardErrors.CardNotFound();
            case CardLinkOutcome.TargetNotFound:
                throw BoardErrors.MemberNotFound();
            case CardLinkOutcome.AlreadyLinked:
                return;
        }

        var card = await cards.FindContentAsync(request.BoardId, request.CardId, cancellationToken)
            ?? throw BoardErrors.CardNotFound();
        var member = await members.FindViewerAsync(request.BoardId, request.UserId, cancellationToken)
            ?? throw BoardErrors.MemberNotFound();
        await activities.AddAsync(
            request.BoardId, new CardAssigned(request.CardId, card.Title, member.DisplayName), cancellationToken);
    }
}
