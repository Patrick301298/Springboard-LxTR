using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Auth.Me;

public sealed class GetMeQueryHandler(IUserRepository users, ICurrentUser currentUser)
    : IRequestHandler<GetMeQuery, UserDto>
{
    public async Task<UserDto> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        // Token còn hạn nhưng user có thể đã bị xóa.
        var user = await users.FindByIdAsync(currentUser.Id, cancellationToken)
            ?? throw new UnauthorizedException("Tài khoản không còn tồn tại.");

        return UserDto.From(user);
    }
}
