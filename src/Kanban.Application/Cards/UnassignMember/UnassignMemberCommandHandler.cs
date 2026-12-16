using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.UnassignMember;

public sealed class UnassignMemberCommandHandler(
    ICardRepository cards,
    IMemberRepository members,
    IActivityRepository activities) : IRequestHandler<UnassignMemberCommand>
{
    public async Task Handle(UnassignMemberCommand request, CancellationToken cancellationToken)
    {
        switch (await cards.UnassignAsync(request.BoardId, request.CardId, request.UserId, cancellationToken))
        {
            case CardUnlinkOutcome.CardNotFound:
                throw BoardErrors.CardNotFound();
            case CardUnlinkOutcome.NotLinked:
                return;
        }

        var card = await cards.FindContentAsync(request.BoardId, request.CardId, cancellationToken)
            ?? throw BoardErrors.CardNotFound();
        var member = await members.FindViewerAsync(request.BoardId, request.UserId, cancellationToken)
            ?? throw BoardErrors.MemberNotFound();
        await activities.AddAsync(
            request.BoardId, new CardUnassigned(request.CardId, card.Title, member.DisplayName), cancellationToken);
    }
}
