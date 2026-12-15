using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Lists.RenameList;

public sealed class RenameListCommandHandler(IListRepository lists) : IRequestHandler<RenameListCommand>
{
    public async Task Handle(RenameListCommand request, CancellationToken cancellationToken)
    {
        var name = BoardList.NormalizeName(request.Name);
        if (!await lists.RenameAsync(request.BoardId, request.ListId, name, cancellationToken))
        {
            throw BoardErrors.ListNotFound();
        }
    }
}
