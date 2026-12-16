using MediatR;

namespace Kanban.Application.Auth.Refresh;

public sealed record RefreshCommand(string RefreshToken) : IRequest<RefreshResult>
{
    public override string ToString() => nameof(RefreshCommand);
}
