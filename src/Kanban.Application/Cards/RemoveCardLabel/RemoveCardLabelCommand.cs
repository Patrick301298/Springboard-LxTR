using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.RemoveCardLabel;

/// <summary>Gỡ label khỏi card. Card vốn không có label đó thì không đổi gì.</summary>
public sealed record RemoveCardLabelCommand(Guid BoardId, Guid CardId, Guid LabelId) : IRequest, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}
