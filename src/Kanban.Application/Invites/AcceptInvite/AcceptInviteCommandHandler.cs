using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Invites.AcceptInvite;

public sealed class AcceptInviteCommandHandler(
    IInviteRepository invites,
    ICurrentUser currentUser,
    IBoardNotifier notifier,
    TimeProvider timeProvider) : IRequestHandler<AcceptInviteCommand, AcceptInviteResult>
{
    public async Task<AcceptInviteResult> Handle(AcceptInviteCommand request, CancellationToken cancellationToken)
    {
        var boardId = await invites.AcceptAsync(
                request.Token, currentUser.Id, timeProvider.GetUtcNow(), cancellationToken)
            ?? throw InviteErrors.NotUsable();

        // Không dùng IBoardCommand được: tới đây mới biết link thuộc board nào.
        await notifier.BoardChangedAsync(boardId);
        return new AcceptInviteResult(boardId);
    }
}
