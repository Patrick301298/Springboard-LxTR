using MediatR;

namespace Kanban.Application.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResult>
{
    public override string ToString() => $"{nameof(LoginCommand)} {{ Email = {Email} }}";
}
