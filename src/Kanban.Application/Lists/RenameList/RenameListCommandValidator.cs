using FluentValidation;
using Kanban.Domain.Boards;

namespace Kanban.Application.Lists.RenameList;

public sealed class RenameListCommandValidator : AbstractValidator<RenameListCommand>
{
    public RenameListCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(BoardList.NameMaxLength).WithName("Tên list");
}
