using Kanban.Application.Activities;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Invites.AcceptInvite;

public sealed class AcceptInviteCommandHandler(
    IInviteRepository invites,
    IActivityRepository activities,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IBoardNotifier notifier,
    TimeProvider timeProvider) : IRequestHandler<AcceptInviteCommand, AcceptInviteResult>
{
    public async Task<AcceptInviteResult> Handle(AcceptInviteCommand request, CancellationToken cancellationToken)
    {
        var accepted = await invites.AcceptAsync(
                request.Token, currentUser.Id, timeProvider.GetUtcNow(), cancellationToken)
            ?? throw InviteErrors.NotUsable();

        if (accepted.IsNewMember)
        {
            await activities.AddAsync(accepted.BoardId, new MemberJoined(), cancellationToken);
            // Không dùng IBoardCommand được: tới đây mới biết link thuộc board nào.
            unitOfWork.AfterCommit(() => notifier.BoardChangedAsync(accepted.BoardId));
        }

        return new AcceptInviteResult(accepted.BoardId);
    }
}
