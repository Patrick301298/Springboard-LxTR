using MediatR;

namespace Kanban.Application.Auth.Register;

public sealed record RegisterCommand(string Email, string Password, string DisplayName) : IRequest<UserDto>
{
    // Record tự sinh ToString() in mọi property, nên phải che password để không lọt vào log.
    public override string ToString() => $"{nameof(RegisterCommand)} {{ Email = {Email} }}";
}
