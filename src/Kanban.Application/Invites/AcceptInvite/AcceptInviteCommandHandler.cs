using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Invites.AcceptInvite;

public sealed class AcceptInviteCommandHandler(
    IInviteRepository invites,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<AcceptInviteCommand, AcceptInviteResult>
{
    public async Task<AcceptInviteResult> Handle(AcceptInviteCommand request, CancellationToken cancellationToken) =>
        new(await invites.AcceptAsync(request.Token, currentUser.Id, timeProvider.GetUtcNow(), cancellationToken)
            ?? throw InviteErrors.NotUsable());
}
