using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.AddCardLabel;

/// <summary>Gắn label vào card. Gắn lại label đã có thì không đổi gì.</summary>
public sealed record AddCardLabelCommand(Guid BoardId, Guid CardId, Guid LabelId) : IRequest, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}
