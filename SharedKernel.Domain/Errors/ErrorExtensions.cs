namespace SharedKernel.Domain.Errors;

public static class ErrorExtensions
{
    public static Error WithLabel(this Error error, string? label)
    {
        if (string.IsNullOrWhiteSpace(label)) return error;
        var newCode = $"{error.Code} [{label}]";
        var newMessage = $"{error.Message} (Rule: {label})";
        return Error.Business(newCode,newMessage);
    }
}