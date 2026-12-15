namespace Kanban.Domain.Boards;

/// <summary>
/// Một thành viên được giao một card. Có <see cref="BoardId"/> để DB kiểm tra được người này là
/// thành viên của board.
/// </summary>
public sealed class CardAssignee(Guid cardId, Guid userId, Guid boardId)
{
    public Guid CardId { get; private set; } = cardId;
    public Guid UserId { get; private set; } = userId;
    public Guid BoardId { get; private set; } = boardId;
}
