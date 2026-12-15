namespace Kanban.Domain.Boards;

public sealed class Card
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 5000;

    public Guid Id { get; private set; }
    public Guid ListId { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public string Position { get; private set; }

    private Card(Guid id, Guid listId, string title, string? description, string position)
    {
        Id = id;
        ListId = listId;
        Title = title;
        Description = description;
        Position = position;
    }

    public static Card Create(Guid listId, string title, string? description, string position) =>
        new(Guid.CreateVersion7(), listId, NormalizeTitle(title), NormalizeDescription(description), position);

    public static string NormalizeTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        return title.Trim();
    }

    /// <summary>Mô tả trống luôn lưu là <c>null</c>, để không có hai cách biểu diễn "không có mô tả".</summary>
    public static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
