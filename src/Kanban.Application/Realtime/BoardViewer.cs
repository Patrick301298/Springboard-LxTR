namespace Kanban.Application.Realtime;

/// <summary>Một người đang mở board.</summary>
public sealed record BoardViewer(Guid UserId, string DisplayName);
