using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Lists.DeleteList;

public sealed class DeleteListCommandHandler(IListRepository lists) : IRequestHandler<DeleteListCommand>
{
    public async Task Handle(DeleteListCommand request, CancellationToken cancellationToken)
    {
        if (!await lists.DeleteAsync(request.BoardId, request.ListId, cancellationToken))
        {
            throw BoardErrors.ListNotFound();
        }
    }
}
