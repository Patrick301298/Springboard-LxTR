namespace Kanban.Application.Cards;

/// <param name="LabelIds">Tên và màu nằm ở danh sách label của board.</param>
public sealed record CardDto(
    Guid Id,
    Guid ListId,
    string Title,
    string? Description,
    string Position,
    DateOnly? DueDate,
    IReadOnlyList<AssigneeDto> Assignees,
    IReadOnlyList<Guid> LabelIds);
