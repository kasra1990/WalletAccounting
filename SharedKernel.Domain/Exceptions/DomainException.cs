using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Exceptions;

public class DomainException : Exception
{
    public Error Error { get; private set; }

    public DomainException(Error error) : base(error)
    {
        Error = error;
    }

    public DomainException(Error error, Exception inner) : base(error, inner)
    {
        Error = error;
    }
}