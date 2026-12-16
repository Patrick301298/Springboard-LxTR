namespace Kanban.Application.Cards;

/// <summary>Phần của card mà form sửa card thay đổi được.</summary>
public sealed record CardContent(string Title, string? Description, DateOnly? DueDate);
