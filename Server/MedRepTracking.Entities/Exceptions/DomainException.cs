namespace MedRepTracking.Entities.Exceptions;

/// <summary>
/// Raised when a domain invariant is violated.
/// Mapped to a 400 ProblemDetails by the presentation-layer exception handler.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }
}