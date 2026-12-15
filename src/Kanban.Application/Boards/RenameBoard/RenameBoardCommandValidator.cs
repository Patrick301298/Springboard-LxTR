using FluentValidation;
using Kanban.Domain.Boards;

namespace Kanban.Application.Boards.RenameBoard;

public sealed class RenameBoardCommandValidator : AbstractValidator<RenameBoardCommand>
{
    public RenameBoardCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(Board.NameMaxLength).WithName("Tên board");
}
