namespace Kanban.Domain.Boards;

/// <summary>Một cột trên board. Không đặt tên là List để khỏi trùng với <see cref="List{T}"/>.</summary>
public sealed class BoardList
{
    public const int NameMaxLength = 100;

    public Guid Id { get; private set; }
    public Guid BoardId { get; private set; }
    public string Name { get; private set; }
    public string Position { get; private set; }

    private BoardList(Guid id, Guid boardId, string name, string position)
    {
        Id = id;
        BoardId = boardId;
        Name = name;
        Position = position;
    }

    public static BoardList Create(Guid boardId, string name, string position) =>
        new(Guid.CreateVersion7(), boardId, NormalizeName(name), position);

    public static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}
