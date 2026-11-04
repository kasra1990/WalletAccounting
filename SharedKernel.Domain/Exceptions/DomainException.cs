using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Exceptions;

/// <summary>Carries a structured domain error through exception-based execution paths.</summary>
public class DomainException : Exception
{
    /// <summary>Gets the structured domain error that caused this exception.</summary>
    public Error Error { get; private set; }

    /// <summary>Creates an exception for the supplied domain error.</summary>
    /// <param name="error">The domain failure to preserve for callers.</param>
    public DomainException(Error error) : base(error)
    {
        Error = error;
    }

    /// <summary>Creates an exception for a domain error and retains the lower-level exception as its cause.</summary>
    /// <param name="error">The structured domain failure.</param>
    /// <param name="inner">The exception that caused or explains the domain failure.</param>
    public DomainException(Error error, Exception inner) : base(error, inner)
    {
        Error = error;
    }
}
