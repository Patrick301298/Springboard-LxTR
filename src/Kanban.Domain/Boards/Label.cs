namespace Kanban.Domain.Boards;

/// <summary>Nhãn dùng chung cho các card trong một board.</summary>
public sealed class Label
{
    public const int NameMaxLength = 50;

    public Guid Id { get; private set; }
    public Guid BoardId { get; private set; }
    public string Name { get; private set; }
    public LabelColor Color { get; private set; }

    private Label(Guid id, Guid boardId, string name, LabelColor color)
    {
        Id = id;
        BoardId = boardId;
        Name = name;
        Color = color;
    }

    public static Label Create(Guid boardId, string name, LabelColor color) =>
        new(Guid.CreateVersion7(), boardId, NormalizeName(name), color);

    public static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}
