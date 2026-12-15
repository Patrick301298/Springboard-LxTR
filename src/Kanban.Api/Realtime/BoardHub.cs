using Kanban.Api.Auth;
using Kanban.Application.Realtime.CanWatchBoard;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Kanban.Api.Realtime;

[Authorize(AuthenticationSchemes = AuthenticationSetup.RealtimeScheme)]
public sealed class BoardHub(IMediator mediator) : Hub<IBoardClient>
{
    public const string Path = "/hubs/board";

    public static string GroupName(Guid boardId) => $"board:{boardId}";

    /// <returns><c>false</c> nếu board không tồn tại hoặc người gọi không phải thành viên.</returns>
    public async Task<bool> JoinBoard(Guid boardId)
    {
        if (!Guid.TryParse(Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var userId)
            || !await mediator.Send(new CanWatchBoardQuery(boardId, userId), Context.ConnectionAborted))
        {
            return false;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(boardId), Context.ConnectionAborted);
        return true;
    }
}
