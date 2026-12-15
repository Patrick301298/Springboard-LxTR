using Kanban.Application.Common.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace Kanban.Api.Realtime;

internal sealed class SignalRBoardNotifier(
    IHubContext<BoardHub, IBoardClient> hub,
    IHttpContextAccessor httpContextAccessor,
    ILogger<SignalRBoardNotifier> logger) : IBoardNotifier
{
    public const string MutationIdHeader = "X-Client-Mutation-Id";

    public async Task BoardChangedAsync(Guid boardId)
    {
        try
        {
            await hub.Clients.Group(BoardHub.GroupName(boardId))
                .BoardChanged(new BoardChangedMessage(boardId, GetClientMutationId()));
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
