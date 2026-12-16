using Kanban.Application.Activities;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Boards.CreateBoard;

public sealed class CreateBoardCommandHandler(
    IBoardRepository boards,
    IActivityRepository activities,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<CreateBoardCommand, BoardDto>
{
    public async Task<BoardDto> Handle(CreateBoardCommand request, CancellationToken cancellationToken)
    {
        var board = Board.Create(request.Name, currentUser.Id, timeProvider.GetUtcNow());
        await boards.AddAsync(board, cancellationToken);
        await activities.AddAsync(board.Id, new BoardCreated(board.Name), cancellationToken);

        return new BoardDto(board.Id, board.Name, BoardRole.Owner, board.CreatedAt);
    }
}
