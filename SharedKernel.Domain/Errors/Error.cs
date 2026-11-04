namespace SharedKernel.Domain.Errors;

/// <summary>Represents an expected application failure using a stable code, human-readable message, and category.</summary>
public sealed class Error
{
    /// <summary>Gets the stable code consumers use to identify this error without parsing its message.</summary>
    public string Code { get; }

    /// <summary>Gets the explanation shown to users or operators.</summary>
    public string Message { get; }

    /// <summary>Gets the category used by callers to choose handling, such as an HTTP status.</summary>
    public ErrorType Type { get; }

    /// <summary>Gets or sets the lower-level error retained when this error wraps another failure.</summary>
    public Error? InnerError { get; set; }

    // Separates the error code and message in diagnostic output.
    private const string Separator = ":";

    /// <summary>Creates a structured error and optionally retains the error that caused it.</summary>
    /// <param name="code">A stable identifier for this error.</param>
    /// <param name="message">A readable explanation of the failure.</param>
    /// <param name="type">The category used by callers to handle the failure.</param>
    /// <param name="innerError">An optional lower-level error that caused this error.</param>
    public Error(string code, string message, ErrorType type, Error? innerError = null)
    {
        Code = code;
        Message = message;
        Type = type;
        InnerError = innerError;
    }
    
    /// <summary>Represents the absence of an error in successful results.</summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    /// <summary>Provides a generic problem error for failures without a more specific classification.</summary>
    public static readonly Error Unexpected = new(
        "Error.Unexpected",
        "Unexpected error occurred.",
        ErrorType.Problem
    );

    /// <summary>Creates a new error that includes another error as its cause while retaining this error's category.</summary>
    /// <param name="inner">The lower-level error to attach.</param>
    /// <returns>A combined error with both codes and messages represented.</returns>
    public Error WithInner(Error inner) =>
        new($"{inner.Code}.{Code}", $"{Message} → {inner.Message}", Type, inner);

    
    /// <summary>Formats the code, message, category, and optional inner error for diagnostics.</summary>
    public override string ToString() =>
        $"{Code}{Separator} {Message} [{Type}]"
        + (InnerError is null ? "" : $" [Inner: {InnerError}]");
    
    /// <summary>Converts an error to its stable code for APIs that accept a string identifier.</summary>
    /// <param name="error">The error whose code should be converted.</param>
    public static implicit operator string(Error error) => error.Code;
    
    
    /// <summary>Creates an error for invalid input or data.</summary>
    /// <param name="code">The stable identifier for the validation error.</param>
    /// <param name="message">The explanation of the invalid input.</param>
    public static Error Validation(string code, string message) =>
        new(code, message, ErrorType.Validation);

    /// <summary>Creates an error for a violated business rule.</summary>
    /// <param name="code">The stable identifier for the business-rule error.</param>
    /// <param name="message">The explanation of the rejected operation.</param>
    public static Error Business(string code, string message) =>
        new(code, message, ErrorType.Business);

    /// <summary>Creates an error indicating that the requested resource does not exist.</summary>
    /// <param name="code">The stable identifier for the missing resource.</param>
    /// <param name="message">The explanation of which resource was not found.</param>
    public static Error NotFound(string code, string message) =>
        new(code, message, ErrorType.NotFound);

    /// <summary>Creates an error indicating that the request conflicts with existing state.</summary>
    /// <param name="code">The stable identifier for the conflict.</param>
    /// <param name="message">The explanation of the conflicting state.</param>
    public static Error Conflict(string code, string message) =>
        new(code, message, ErrorType.Conflict);

    /// <summary>Creates an error indicating that the caller is not authorized.</summary>
    /// <param name="code">The stable identifier for the authorization failure.</param>
    /// <param name="message">The explanation of why access was denied.</param>
    public static Error Unauthorized(string code, string message) =>
        new(code, message, ErrorType.Unauthorized);

    /// <summary>Creates a general technical or unexpected problem error.</summary>
    /// <param name="code">The stable identifier for the problem.</param>
    /// <param name="message">The explanation of the problem.</param>
    public static Error Problem(string code, string message) =>
        new(code, message, ErrorType.Problem);
}
