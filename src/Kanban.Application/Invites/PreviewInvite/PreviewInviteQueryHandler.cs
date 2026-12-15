using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Invites.PreviewInvite;

public sealed class PreviewInviteQueryHandler(
    IInviteRepository invites,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<PreviewInviteQuery, InvitePreviewDto>
{
    public async Task<InvitePreviewDto> Handle(PreviewInviteQuery request, CancellationToken cancellationToken) =>
        await invites.PreviewAsync(request.Token, currentUser.Id, timeProvider.GetUtcNow(), cancellationToken)
            ?? throw InviteErrors.NotUsable();
}
