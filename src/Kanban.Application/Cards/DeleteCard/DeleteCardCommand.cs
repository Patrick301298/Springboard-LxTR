using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.DeleteCard;

public sealed record DeleteCardCommand(Guid BoardId, Guid CardId) : IRequest, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}
