using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Members.RemoveMember;

public sealed class RemoveMemberCommandHandler(IMemberRepository members, IBoardRepository boards)
    : IRequestHandler<RemoveMemberCommand>
{
    public async Task Handle(RemoveMemberCommand request, CancellationToken cancellationToken)
    {
        if (!await members.TryRemoveAsync(request.BoardId, request.UserId, cancellationToken))
        {
            throw await boards.ExplainFailureAsync(request.BoardId, request.UserId, cancellationToken);
        }
    }
}
