using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Labels.DeleteLabel;

public sealed class DeleteLabelCommandHandler(ILabelRepository labels) : IRequestHandler<DeleteLabelCommand>
{
    public async Task Handle(DeleteLabelCommand request, CancellationToken cancellationToken)
    {
        if (!await labels.DeleteAsync(request.BoardId, request.LabelId, cancellationToken))
        {
            throw BoardErrors.LabelNotFound();
        }
    }
}
