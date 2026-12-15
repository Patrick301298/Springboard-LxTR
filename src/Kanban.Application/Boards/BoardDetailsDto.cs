using Kanban.Application.Labels;
using Kanban.Application.Lists;
using Kanban.Domain.Boards;

namespace Kanban.Application.Boards;

/// <summary>Toàn bộ dữ liệu để vẽ trang board.</summary>
/// <param name="Lists">Đã sắp theo position.</param>
public sealed record BoardDetailsDto(
    Guid Id,
    string Name,
    BoardRole Role,
    DateTimeOffset CreatedAt,
    IReadOnlyList<LabelDto> Labels,
    IReadOnlyList<ListDto> Lists);
