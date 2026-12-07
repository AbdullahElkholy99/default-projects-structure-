namespace MedRepTracking.Core.Common;

using MedRepTracking.Core.Result;
using MediatR;

/// <summary>Command whose handler returns a bare <see cref="Result"/> (no payload).</summary>
public interface ICommand : IRequest<Result>
{
}