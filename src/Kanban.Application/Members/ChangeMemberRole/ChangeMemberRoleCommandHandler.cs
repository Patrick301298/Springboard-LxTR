using Kanban.Application.Activities;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Members.ChangeMemberRole;

public sealed class ChangeMemberRoleCommandHandler(
    IMemberRepository members,
    IBoardRepository boards,
    IActivityRepository activities) : IRequestHandler<ChangeMemberRoleCommand>
{
    public async Task Handle(ChangeMemberRoleCommand request, CancellationToken cancellationToken)
    {
        var member = await members.FindViewerAsync(request.BoardId, request.UserId, cancellationToken);
        var oldRole = await boards.GetRoleAsync(request.BoardId, request.UserId, cancellationToken);

        if (member is null
            || !await members.TryChangeRoleAsync(request.BoardId, request.UserId, request.Role, cancellationToken))
        {
            throw await boards.ExplainFailureAsync(request.BoardId, request.UserId, cancellationToken);
        }

        if (request.Role != oldRole)
        {
            await activities.AddAsync(
                request.BoardId, new MemberRoleChanged(member.DisplayName, request.Role), cancellationToken);
        }
    }
}
