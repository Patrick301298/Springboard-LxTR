using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Labels.UpdateLabel;

public sealed record UpdateLabelCommand(Guid BoardId, Guid LabelId, string Name, LabelColor Color)
    : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}
