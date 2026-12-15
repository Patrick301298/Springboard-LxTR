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

    /// <summary>Chỉ có ngày, không có giờ, nên mọi múi giờ đều thấy cùng một hạn.</summary>
    public DateOnly? DueDate { get; private set; }

    /// <summary>
    /// Tăng 1 mỗi lần sửa tiêu đề, mô tả hoặc hạn, để phát hiện hai người cùng sửa. Di chuyển card và
    /// gắn người hay label không tăng: chúng không ghi đè nội dung ai đang gõ.
    /// </summary>
    public int Version { get; private set; } = 1;

    private Card(Guid id, Guid listId, string title, string? description, string position, DateOnly? dueDate)
    {
        Id = id;
        ListId = listId;
        Title = title;
        Description = description;
        Position = position;
        DueDate = dueDate;
    }

    public static Card Create(
        Guid listId, string title, string? description, string position, DateOnly? dueDate) =>
        new(Guid.CreateVersion7(), listId, NormalizeTitle(title), NormalizeDescription(description), position, dueDate);

    public static string NormalizeTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        return title.Trim();
    }

    /// <summary>Mô tả trống luôn lưu là <c>null</c>, để không có hai cách biểu diễn "không có mô tả".</summary>
    public static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
