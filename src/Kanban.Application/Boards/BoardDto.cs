using Kanban.Domain.Boards;

namespace Kanban.Application.Boards;

/// <param name="Role">Role của người đang gọi, để frontend biết nên hiện nút nào.</param>
public sealed record BoardDto(Guid Id, string Name, BoardRole Role, DateTimeOffset CreatedAt);
