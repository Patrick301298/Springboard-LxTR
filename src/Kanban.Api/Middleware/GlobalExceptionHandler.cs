using FluentValidation;
using Kanban.Application.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Middleware;

/// <summary>Đổi exception của tầng Application thành ProblemDetails. Exception lạ để mặc định trả 500.</summary>
public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            ValidationException ex => new HttpValidationProblemDetails(
                ex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = StatusCodes.Status400BadRequest
            },
            UnauthorizedException => Problem(StatusCodes.Status401Unauthorized, exception),
            ForbiddenException => Problem(StatusCodes.Status403Forbidden, exception),
            NotFoundException => Problem(StatusCodes.Status404NotFound, exception),
            ConflictException => Problem(StatusCodes.Status409Conflict, exception),
            _ => null
        };

        if (problem is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem
        });
    }

    private static ProblemDetails Problem(int status, Exception exception) =>
        new() { Status = status, Detail = exception.Message };
}
