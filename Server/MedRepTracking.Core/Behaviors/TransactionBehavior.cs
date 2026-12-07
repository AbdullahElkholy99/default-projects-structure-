namespace MedRepTracking.Core.Behaviors;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Result;
using MediatR;

/// <summary>
/// Wraps every command (anything that is not an <see cref="IQuery"/>) in a database transaction.
/// Repositories never call SaveChanges; the UnitOfWork persists and commits here. On a failed
/// <see cref="Result"/> the transaction is rolled back (disposed without commit).
/// </summary>
public sealed class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public TransactionBehavior(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is IQuery)
        {
            return await next();
        }

        await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

        var response = await next();

        var result = response as Result;

        if (result?.IsSuccess != false)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return response;
    }
}