using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Members.ListMembers;

public sealed record ListMembersQuery(Guid BoardId) : IRequest<IReadOnlyList<MemberDto>>, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Viewer;
}
