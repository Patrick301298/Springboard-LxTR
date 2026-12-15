using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Members.ListMembers;

public sealed class ListMembersQueryHandler(IMemberRepository members)
    : IRequestHandler<ListMembersQuery, IReadOnlyList<MemberDto>>
{
    public Task<IReadOnlyList<MemberDto>> Handle(ListMembersQuery request, CancellationToken cancellationToken) =>
        members.ListAsync(request.BoardId, cancellationToken);
}
