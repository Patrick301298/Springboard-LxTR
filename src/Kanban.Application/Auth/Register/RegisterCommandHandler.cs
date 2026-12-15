using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;
using MediatR;

namespace Kanban.Application.Auth.Register;

public sealed class RegisterCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    TimeProvider timeProvider) : IRequestHandler<RegisterCommand, UserDto>
{
    public async Task<UserDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = User.Create(
            request.Email,
            passwordHasher.Hash(request.Password),
            request.DisplayName,
            timeProvider.GetUtcNow());

        if (!await users.TryAddAsync(user, cancellationToken))
        {
            throw new ConflictException("Email đã được sử dụng.");
        }

        return new UserDto(user.Id, user.Email, user.DisplayName);
    }
}
