using Kanban.Application.Activities;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Labels.CreateLabel;

public sealed class CreateLabelCommandHandler(
    ILabelRepository labels,
    IActivityRepository activities) : IRequestHandler<CreateLabelCommand, LabelDto>
{
    public async Task<LabelDto> Handle(CreateLabelCommand request, CancellationToken cancellationToken)
    {
        var label = Label.Create(request.BoardId, request.Name, request.Color);
        await labels.AddAsync(label, cancellationToken);
        await activities.AddAsync(request.BoardId, new LabelCreated(label.Name), cancellationToken);

        return new LabelDto(label.Id, label.Name, label.Color);
    }
}
