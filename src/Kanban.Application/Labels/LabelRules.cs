using FluentValidation;
using Kanban.Domain.Boards;

namespace Kanban.Application.Labels;

internal static class LabelRules
{
    public static void ValidLabelName<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.NotEmpty().MaximumLength(Label.NameMaxLength).WithName("Tên label");

    public static void ValidLabelColor<T>(this IRuleBuilderInitial<T, LabelColor> rule) =>
        rule.IsInEnum().WithMessage("Màu không hợp lệ.");
}
