using Kanban.Application.Cards;

namespace Kanban.Application.Lists;

/// <param name="Cards">Đã sắp theo position.</param>
public sealed record ListDto(Guid Id, string Name, string Position, IReadOnlyList<CardDto> Cards);
