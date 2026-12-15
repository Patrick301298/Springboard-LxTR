using FluentValidation;
using Kanban.Application.Boards;
using Kanban.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            // Thứ tự quan trọng: kiểm tra quyền trước, để người ngoài không nhận được lỗi validation.
            config.AddOpenBehavior(typeof(BoardAuthorizationBehavior<,>));
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
