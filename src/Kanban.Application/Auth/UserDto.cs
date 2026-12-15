using Kanban.Domain.Users;

namespace Kanban.Application.Auth;

public sealed record UserDto(Guid Id, string Email, string DisplayName)
{
    internal static UserDto From(User user) => new(user.Id, user.Email, user.DisplayName);
}
