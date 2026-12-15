using Kanban.Domain.Users;

namespace Kanban.Application.Common.Interfaces;

public interface IAccessTokenGenerator
{
    AccessToken Generate(User user);
}

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);
