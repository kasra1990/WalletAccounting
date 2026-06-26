namespace SharedKernel.Domain.Errors;

public sealed class Error
{
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }
    public Error? InnerError { get; set; }

    private const string Separator = ":";


    public Error(string code, string message, ErrorType type, Error? innerError = null)
    {
        Code = code;
        Message = message;
        Type = type;
        InnerError = innerError;
    }
    
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    public static readonly Error Unexpected = new(
        "Error.Unexpected",
        "Unexpected error occurred.",
        ErrorType.Problem
    );

    public Error WithInner(Error inner) =>
        new($"{inner.Code}.{Code}", $"{Message} → {inner.Message}", Type, inner);

    
    public override string ToString() =>
        $"{Code}{Separator} {Message} [{Type}]"
        + (InnerError is null ? "" : $" [Inner: {InnerError}]");
    
    public static implicit operator string(Error error) => error.Code;
    
    
    public static Error Validation(string code, string message) =>
        new(code, message, ErrorType.Validation);

    public static Error Business(string code, string message) =>
        new(code, message, ErrorType.Business);

    public static Error NotFound(string code, string message) =>
        new(code, message, ErrorType.NotFound);

    public static Error Conflict(string code, string message) =>
        new(code, message, ErrorType.Conflict);

    public static Error Unauthorized(string code, string message) =>
        new(code, message, ErrorType.Unauthorized);

    public static Error Problem(string code, string message) =>
        new(code, message, ErrorType.Problem);
}