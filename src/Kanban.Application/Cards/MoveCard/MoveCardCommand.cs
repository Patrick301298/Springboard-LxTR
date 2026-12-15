using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.MoveCard;

/// <param name="ListId">List đích, có thể là chính list hiện tại.</param>
/// <param name="PreviousCardId">Card đứng ngay trên vị trí thả, <c>null</c> là thả lên đầu list.</param>
public sealed record MoveCardCommand(Guid BoardId, Guid CardId, Guid ListId, Guid? PreviousCardId)
    : IRequest<CardDto>, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}
