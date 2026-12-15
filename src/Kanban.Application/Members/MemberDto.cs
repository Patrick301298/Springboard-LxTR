using Kanban.Domain.Boards;

namespace Kanban.Application.Members;

public sealed record MemberDto(Guid UserId, string Email, string DisplayName, BoardRole Role);
