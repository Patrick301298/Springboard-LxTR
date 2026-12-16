using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Labels.DeleteLabel;

public sealed class DeleteLabelCommandHandler(
    ILabelRepository labels,
    IActivityRepository activities) : IRequestHandler<DeleteLabelCommand>
{
    public async Task Handle(DeleteLabelCommand request, CancellationToken cancellationToken)
    {
        var label = await labels.FindAsync(request.BoardId, request.LabelId, cancellationToken);

        if (label is null || !await labels.DeleteAsync(request.BoardId, request.LabelId, cancellationToken))
        {
            throw BoardErrors.LabelNotFound();
        }

        await activities.AddAsync(request.BoardId, new LabelDeleted(label.Name), cancellationToken);
    }
}
