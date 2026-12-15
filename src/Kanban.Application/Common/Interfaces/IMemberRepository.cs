using Kanban.Application.Members;
using Kanban.Domain.Boards;

namespace Kanban.Application.Common.Interfaces;

public interface IMemberRepository
{
    /// <summary>Owner đứng đầu, sau đó theo thứ tự tham gia.</summary>
    Task<IReadOnlyList<MemberDto>> ListAsync(Guid boardId, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu user đã là thành viên.</returns>
    Task<bool> TryAddAsync(BoardMember member, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu user không phải thành viên, hoặc là owner.</returns>
    Task<bool> TryChangeRoleAsync(Guid boardId, Guid userId, BoardRole role, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu user không phải thành viên, hoặc là owner.</returns>
    Task<bool> TryRemoveAsync(Guid boardId, Guid userId, CancellationToken cancellationToken);
}
