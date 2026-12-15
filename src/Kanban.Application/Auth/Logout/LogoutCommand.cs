using MediatR;

namespace Kanban.Application.Auth.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest
{
    public override string ToString() => nameof(LogoutCommand);
}
