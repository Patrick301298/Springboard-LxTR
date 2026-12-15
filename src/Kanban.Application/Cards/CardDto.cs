namespace Kanban.Application.Cards;

/// <param name="Version">Gửi lại khi sửa card, để server biết bản đang sửa có còn mới không.</param>
/// <param name="LabelIds">Tên và màu nằm ở danh sách label của board.</param>
public sealed record CardDto(
    Guid Id,
    Guid ListId,
    string Title,
    string? Description,
    string Position,
    DateOnly? DueDate,
    int Version,
    IReadOnlyList<AssigneeDto> Assignees,
    IReadOnlyList<Guid> LabelIds);
