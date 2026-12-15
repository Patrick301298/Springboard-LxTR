using FluentValidation;
using Kanban.Domain.Boards;

namespace Kanban.Application.Lists.CreateList;

public sealed class CreateListCommandValidator : AbstractValidator<CreateListCommand>
{
    public CreateListCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(BoardList.NameMaxLength).WithName("Tên list");
}
