namespace SharedKernel.Domain.Errors;

public enum ErrorType
{
    None,
    Validation,
    Business,
    NotFound,
    Conflict,
    Unauthorized,
    Problem
}