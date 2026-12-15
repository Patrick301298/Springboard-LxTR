using Kanban.Domain.Boards;

namespace Kanban.Application.Invites;

public sealed record InviteDto(string Token, BoardRole Role, DateTimeOffset ExpiresAt);
