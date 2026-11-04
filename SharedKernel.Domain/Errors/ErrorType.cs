namespace SharedKernel.Domain.Errors;

/// <summary>Classifies errors so application and presentation layers can handle them consistently.</summary>
public enum ErrorType
{
    /// <summary>Indicates that no error occurred.</summary>
    None,
    /// <summary>Indicates invalid input or failed validation.</summary>
    Validation,
    /// <summary>Indicates that a business rule rejected the operation.</summary>
    Business,
    /// <summary>Indicates that a requested resource could not be found.</summary>
    NotFound,
    /// <summary>Indicates a conflict with existing state or data.</summary>
    Conflict,
    /// <summary>Indicates that the caller lacks required authorization.</summary>
    Unauthorized,
    /// <summary>Indicates a general application or infrastructure problem.</summary>
    Problem
}
