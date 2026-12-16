using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Lists.DeleteList;

public sealed class DeleteListCommandHandler(
    IListRepository lists,
    IActivityRepository activities) : IRequestHandler<DeleteListCommand>
{
    public async Task Handle(DeleteListCommand request, CancellationToken cancellationToken)
    {
        var name = await lists.FindNameAsync(request.BoardId, request.ListId, cancellationToken);

        if (name is null || !await lists.DeleteAsync(request.BoardId, request.ListId, cancellationToken))
        {
            throw BoardErrors.ListNotFound();
        }

        await activities.AddAsync(request.BoardId, new ListDeleted(name), cancellationToken);
    }
}
