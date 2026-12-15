using Kanban.Application.Realtime;

namespace Kanban.Api.Realtime;

/// <summary>
/// Kết nối nào đang xem board nào. Nằm trong bộ nhớ nên chỉ đúng khi chạy một server: chạy nhiều server thì
/// phải chuyển sang nơi dùng chung như Redis. Không lưu vào DB, vì server chết đột ngột sẽ để lại "người ma".
/// </summary>
public sealed class BoardPresence
{
    private readonly Lock _lock = new();
    private readonly Dictionary<Guid, Dictionary<string, BoardViewer>> _boards = [];
    private long _revision;

    public PresenceChangedMessage Join(Guid boardId, string connectionId, BoardViewer viewer)
    {
        lock (_lock)
        {
            if (!_boards.TryGetValue(boardId, out var connections))
            {
                _boards[boardId] = connections = [];
            }

            connections[connectionId] = viewer;
            return Snapshot(boardId);
        }
    }

    /// <summary>Bỏ một kết nối khỏi mọi board nó đang xem.</summary>
    /// <returns>Danh sách người xem mới của từng board bị ảnh hưởng.</returns>
    public IReadOnlyList<PresenceChangedMessage> Leave(string connectionId)
    {
        lock (_lock)
        {
            var boardIds = _boards.Where(board => board.Value.ContainsKey(connectionId)).Select(board => board.Key);
            return boardIds.ToList().ConvertAll(boardId => Remove(boardId, [connectionId]));
        }
    }

    /// <summary>Bỏ mọi kết nối của một người khỏi board. Một người có thể mở nhiều tab.</summary>
    public (IReadOnlyList<string> ConnectionIds, PresenceChangedMessage Message) RemoveUser(Guid boardId, Guid userId)
    {
        lock (_lock)
        {
            var connectionIds = _boards.GetValueOrDefault(boardId, [])
                .Where(connection => connection.Value.UserId == userId)
                .Select(connection => connection.Key)
                .ToList();
            return (connectionIds, Remove(boardId, connectionIds));
        }
    }

    private PresenceChangedMessage Remove(Guid boardId, List<string> connectionIds)
    {
        if (_boards.TryGetValue(boardId, out var connections))
        {
            connectionIds.ForEach(id => connections.Remove(id));
            if (connections.Count == 0)
            {
                _boards.Remove(boardId);
            }
        }

        return Snapshot(boardId);
    }

    private PresenceChangedMessage Snapshot(Guid boardId)
    {
        var viewers = _boards.GetValueOrDefault(boardId, []).Values
            .DistinctBy(viewer => viewer.UserId)
            .OrderBy(viewer => viewer.DisplayName)
            .ThenBy(viewer => viewer.UserId)
            .ToList();

        return new PresenceChangedMessage(boardId, ++_revision, viewers);
    }
}
