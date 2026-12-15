using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Members.ChangeMemberRole;

public sealed class ChangeMemberRoleCommandHandler(IMemberRepository members, IBoardRepository boards)
    : IRequestHandler<ChangeMemberRoleCommand>
{
    public async Task Handle(ChangeMemberRoleCommand request, CancellationToken cancellationToken)
    {
        if (!await members.TryChangeRoleAsync(request.BoardId, request.UserId, request.Role, cancellationToken))
        {
            throw await boards.ExplainFailureAsync(request.BoardId, request.UserId, cancellationToken);
        }
    }
}
