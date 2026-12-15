using Kanban.Application.Common.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace Kanban.Api.Realtime;

internal sealed class SignalRBoardNotifier(
    IHubContext<BoardHub, IBoardClient> hub,
    BoardPresence presence,
    IHttpContextAccessor httpContextAccessor,
    ILogger<SignalRBoardNotifier> logger) : IBoardNotifier
{
    public const string MutationIdHeader = "X-Client-Mutation-Id";

    public Task BoardChangedAsync(Guid boardId) => TrySendAsync(boardId, () =>
        hub.Clients.Group(BoardHub.GroupName(boardId))
            .BoardChanged(new BoardChangedMessage(boardId, GetClientMutationId())));

    public Task MemberRemovedAsync(Guid boardId, Guid userId) => TrySendAsync(boardId, async () =>
    {
        var group = BoardHub.GroupName(boardId);
        var (connectionIds, message) = presence.RemoveUser(boardId, userId);

        foreach (var connectionId in connectionIds)
        {
            await hub.Groups.RemoveFromGroupAsync(connectionId, group);
        }

        // Họ không còn trong group nên phải báo riêng. Client tải lại, nhận 404 và hiện "Không tìm thấy board".
        await hub.Clients.Clients(connectionIds).BoardChanged(new BoardChangedMessage(boardId, null));
        await hub.Clients.Group(group).PresenceChanged(message);
    });

    private async Task TrySendAsync(Guid boardId, Func<Task> send)
    {
        try
        {
            await send();
        }
        catch (Exception exception)
        {
            // Dữ liệu đã lưu. Trả lỗi lúc này sẽ khiến client tưởng thao tác thất bại.
            logger.LogError(exception, "Không gửi được thông báo realtime cho board {BoardId}", boardId);
        }
    }

    // Chỉ nhận GUID, để không gửi một chuỗi tùy ý của người này tới trình duyệt của người khác.
    private Guid? GetClientMutationId() =>
        Guid.TryParse(httpContextAccessor.HttpContext?.Request.Headers[MutationIdHeader], out var id) ? id : null;
}
