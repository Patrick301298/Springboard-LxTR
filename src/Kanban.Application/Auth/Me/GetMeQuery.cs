using MediatR;

namespace Kanban.Application.Auth.Me;

public sealed record GetMeQuery : IRequest<UserDto>;
