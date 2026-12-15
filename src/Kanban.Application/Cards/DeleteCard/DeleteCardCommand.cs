using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.DeleteCard;

public sealed record DeleteCardCommand(Guid BoardId, Guid CardId) : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}
