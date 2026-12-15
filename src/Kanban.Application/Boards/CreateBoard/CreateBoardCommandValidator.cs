using FluentValidation;
using Kanban.Domain.Boards;

namespace Kanban.Application.Boards.CreateBoard;

public sealed class CreateBoardCommandValidator : AbstractValidator<CreateBoardCommand>
{
    public CreateBoardCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(Board.NameMaxLength).WithName("Tên board");
}
