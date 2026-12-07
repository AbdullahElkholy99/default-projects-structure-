namespace MedRepTracking.Core.Common;

using MedRepTracking.Core.Result;
using MediatR;

/// <summary>Generic command returning a <see cref="Result{TResponse}"/> payload.</summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}