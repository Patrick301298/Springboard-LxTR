using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Labels.UpdateLabel;

public sealed class UpdateLabelCommandHandler(
    ILabelRepository labels,
    IActivityRepository activities) : IRequestHandler<UpdateLabelCommand>
{
    public async Task Handle(UpdateLabelCommand request, CancellationToken cancellationToken)
    {
        var name = Label.NormalizeName(request.Name);
        var old = await labels.FindAsync(request.BoardId, request.LabelId, cancellationToken);

        if (old is null
            || !await labels.UpdateAsync(request.BoardId, request.LabelId, name, request.Color, cancellationToken))
        {
            throw BoardErrors.LabelNotFound();
        }

        if (name != old.Name || request.Color != old.Color)
        {
            await activities.AddAsync(request.BoardId, new LabelUpdated(old.Name, name), cancellationToken);
        }
    }
}
