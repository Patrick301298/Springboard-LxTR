using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Labels.UpdateLabel;

public sealed class UpdateLabelCommandHandler(ILabelRepository labels) : IRequestHandler<UpdateLabelCommand>
{
    public async Task Handle(UpdateLabelCommand request, CancellationToken cancellationToken)
    {
        var name = Label.NormalizeName(request.Name);
        if (!await labels.UpdateAsync(request.BoardId, request.LabelId, name, request.Color, cancellationToken))
        {
            throw BoardErrors.LabelNotFound();
        }
    }
}
