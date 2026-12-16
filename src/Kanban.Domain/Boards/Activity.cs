namespace Kanban.Domain.Boards;

/// <summary>Một dòng nhật ký của board. Chỉ thêm, không sửa.</summary>
public sealed class Activity(Guid boardId, Guid actorId, string type, string payload, DateTimeOffset createdAt)
{
    public const int TypeMaxLength = 50;

    /// <summary>Do DB cấp, tăng dần, nên dùng luôn để sắp xếp và phân trang.</summary>
    public long Id { get; private set; }

    public Guid BoardId { get; private set; } = boardId;
    public Guid ActorId { get; private set; } = actorId;
    public string Type { get; private set; } = type;

    /// <summary>JSON, cấu trúc tùy theo <see cref="Type"/>.</summary>
    public string Payload { get; private set; } = payload;

    public DateTimeOffset CreatedAt { get; private set; } = createdAt;
}
