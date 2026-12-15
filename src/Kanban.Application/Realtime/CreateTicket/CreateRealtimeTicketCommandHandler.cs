using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Realtime.CreateTicket;

public sealed class CreateRealtimeTicketCommandHandler(ICurrentUser currentUser, IRealtimeTicketGenerator tickets)
    : IRequestHandler<CreateRealtimeTicketCommand, RealtimeTicketDto>
{
    public Task<RealtimeTicketDto> Handle(CreateRealtimeTicketCommand request, CancellationToken cancellationToken) =>
        Task.FromResult(new RealtimeTicketDto(tickets.GenerateTicket(currentUser.Id)));
}
