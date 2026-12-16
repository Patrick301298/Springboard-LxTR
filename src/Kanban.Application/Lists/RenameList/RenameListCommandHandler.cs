using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Lists.RenameList;

public sealed class RenameListCommandHandler(
    IListRepository lists,
    IActivityRepository activities) : IRequestHandler<RenameListCommand>
{
    public async Task Handle(RenameListCommand request, CancellationToken cancellationToken)
    {
        var name = BoardList.NormalizeName(request.Name);
        var oldName = await lists.FindNameAsync(request.BoardId, request.ListId, cancellationToken);

        if (oldName is null || !await lists.RenameAsync(request.BoardId, request.ListId, name, cancellationToken))
        {
            throw BoardErrors.ListNotFound();
        }

        if (name != oldName)
        {
            await activities.AddAsync(request.BoardId, new ListRenamed(oldName, name), cancellationToken);
        }
    }
}
