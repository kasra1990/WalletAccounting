
namespace SharedKernel.Domain.Rules.Domain;

public static class GuidRules
{
    public static bool IsNotEmpty(Guid? value) =>
       value is not null && !Guid.Empty.Equals(value);
    
}
