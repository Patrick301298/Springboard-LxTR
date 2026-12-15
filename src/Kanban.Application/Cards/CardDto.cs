namespace Kanban.Application.Cards;

public sealed record CardDto(Guid Id, Guid ListId, string Title, string? Description, string Position);
