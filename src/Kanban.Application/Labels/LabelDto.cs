using Kanban.Domain.Boards;

namespace Kanban.Application.Labels;

public sealed record LabelDto(Guid Id, string Name, LabelColor Color);
