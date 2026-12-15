using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Invites.GetInvite;

public sealed class GetInviteQueryHandler(IInviteRepository invites, TimeProvider timeProvider)
    : IRequestHandler<GetInviteQuery, InviteDto?>
{
    public Task<InviteDto?> Handle(GetInviteQuery request, CancellationToken cancellationToken) =>
        invites.FindForBoardAsync(request.BoardId, timeProvider.GetUtcNow(), cancellationToken);
}
