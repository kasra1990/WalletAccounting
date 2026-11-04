
namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Provides reusable validity checks for nullable Guid values.</summary>
public static class GuidRules
{
    /// <summary>Checks that the value exists and is not Guid.Empty.</summary>
    /// <param name="value">The optional identifier to validate.</param>
    public static bool IsNotEmpty(Guid? value) =>
       value is not null && !Guid.Empty.Equals(value);
    
}
