using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Lists.CreateList;

public sealed class CreateListCommandHandler(IListRepository lists) : IRequestHandler<CreateListCommand, ListDto>
{
    public async Task<ListDto> Handle(CreateListCommand request, CancellationToken cancellationToken)
    {
        var list = await lists.AppendAsync(
            request.BoardId,
            position => BoardList.Create(request.BoardId, request.Name, position),
            cancellationToken) ?? throw BoardErrors.NotFound();

        return new ListDto(list.Id, list.Name, list.Position, []);
    }
}
