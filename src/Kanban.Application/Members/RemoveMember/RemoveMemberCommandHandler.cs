using Kanban.Application.Activities;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Members.RemoveMember;

public sealed class RemoveMemberCommandHandler(
    IMemberRepository members,
    IBoardRepository boards,
    IActivityRepository activities,
    IUnitOfWork unitOfWork,
    IBoardNotifier notifier) : IRequestHandler<RemoveMemberCommand>
{
    public async Task Handle(RemoveMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await members.FindViewerAsync(request.BoardId, request.UserId, cancellationToken);

        if (member is null || !await members.TryRemoveAsync(request.BoardId, request.UserId, cancellationToken))
        {
            throw await boards.ExplainFailureAsync(request.BoardId, request.UserId, cancellationToken);
        }

        await activities.AddAsync(request.BoardId, new MemberRemoved(member.DisplayName), cancellationToken);
        unitOfWork.AfterCommit(() => notifier.MemberRemovedAsync(request.BoardId, request.UserId));
    }
}
