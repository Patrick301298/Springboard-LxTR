using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Invites.DeleteInvite;

public sealed class DeleteInviteCommandHandler(IInviteRepository invites) : IRequestHandler<DeleteInviteCommand>
{
    public Task Handle(DeleteInviteCommand request, CancellationToken cancellationToken) =>
        invites.DeleteAsync(request.BoardId, cancellationToken);
}
