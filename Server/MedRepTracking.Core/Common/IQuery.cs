namespace MedRepTracking.Core.Common;

using MedRepTracking.Core.Result;
using MediatR;

/// <summary>Non-generic marker used by pipeline behaviors at runtime.</summary>
public interface IQuery
{
}

/// <summary>Query returning a <see cref="Result{TResponse}"/> payload. Read-only, never transaction-wrapped.</summary>
public interface IQuery<TResponse> : IQuery, IRequest<Result<TResponse>>
{
}