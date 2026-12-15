namespace Kanban.Domain.Boards;

public sealed class BoardMember(Guid boardId, Guid userId, BoardRole role, DateTimeOffset joinedAt)
{
    public Guid BoardId { get; private set; } = boardId;
    public Guid UserId { get; private set; } = userId;
    public BoardRole Role { get; private set; } = role;
    public DateTimeOffset JoinedAt { get; private set; } = joinedAt;
}
