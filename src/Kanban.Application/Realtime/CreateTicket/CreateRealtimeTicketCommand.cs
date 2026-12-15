using MediatR;

namespace Kanban.Application.Realtime.CreateTicket;

public sealed record CreateRealtimeTicketCommand : IRequest<RealtimeTicketDto>;
