using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Common.Behaviors;

public sealed class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ITransactionalCommand
{
    public Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken) =>
        unitOfWork.ExecuteAsync(() => next(cancellationToken), cancellationToken);
}
