using Kanban.Api.Auth;
using Kanban.Application.Realtime.FindViewer;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Kanban.Api.Realtime;

[Authorize(AuthenticationSchemes = AuthenticationSetup.RealtimeScheme)]
public sealed class BoardHub(IMediator mediator, BoardPresence presence) : Hub<IBoardClient>
{
    public const string Path = "/hubs/board";

    public static string GroupName(Guid boardId) => $"board:{boardId}";

    /// <returns><c>false</c> nếu board không tồn tại hoặc người gọi không phải thành viên.</returns>
    public async Task<bool> JoinBoard(Guid boardId)
    {
        if (!Guid.TryParse(Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var userId))
        {
            return false;
        }

        var query = new FindViewerQuery(boardId, userId);
        if (await mediator.Send(query, Context.ConnectionAborted) is not { } viewer)
        {
            return false;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(boardId), Context.ConnectionAborted);
        var joined = presence.Join(boardId, Context.ConnectionId, viewer);

        // Kiểm tra lại: nếu bị gỡ khỏi board ngay giữa hai bước trên thì lúc đó presence chưa có kết nối này,
        // nên không ai đưa nó ra khỏi group.
        if (await mediator.Send(query, Context.ConnectionAborted) is null)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(boardId));
            await LeaveAsync();
            return false;
        }

        await Clients.Group(GroupName(boardId)).PresenceChanged(joined);
        return true;
    }

    /// <summary>SignalR tự bỏ kết nối khỏi group, còn presence thì phải tự dọn.</summary>
    public override Task OnDisconnectedAsync(Exception? exception) => LeaveAsync();

    private async Task LeaveAsync()
    {
        foreach (var message in presence.Leave(Context.ConnectionId))
        {
            await Clients.Group(GroupName(message.BoardId)).PresenceChanged(message);
        }
    }
}
