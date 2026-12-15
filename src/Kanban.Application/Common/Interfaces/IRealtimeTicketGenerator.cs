namespace Kanban.Application.Common.Interfaces;

public interface IRealtimeTicketGenerator
{
    /// <summary>Token sống rất ngắn, chỉ dùng để mở kết nối realtime.</summary>
    string GenerateTicket(Guid userId);
}
