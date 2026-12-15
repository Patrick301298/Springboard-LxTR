using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Labels.DeleteLabel;

/// <summary>Xóa label khỏi board, đồng thời gỡ nó khỏi mọi card.</summary>
public sealed record DeleteLabelCommand(Guid BoardId, Guid LabelId) : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}
