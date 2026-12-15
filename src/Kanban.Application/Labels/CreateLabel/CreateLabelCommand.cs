using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Labels.CreateLabel;

public sealed record CreateLabelCommand(Guid BoardId, string Name, LabelColor Color) : IRequest<LabelDto>, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}
