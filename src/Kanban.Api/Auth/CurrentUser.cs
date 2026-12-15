using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Kanban.Api.Auth;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid Id =>
        Guid.TryParse(httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id)
            ? id
            : throw new UnauthorizedException("Chưa đăng nhập.");
}
