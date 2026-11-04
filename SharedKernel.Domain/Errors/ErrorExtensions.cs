namespace SharedKernel.Domain.Errors;

/// <summary>Provides contextual helpers for enriching domain errors without changing call-site structure.</summary>
public static class ErrorExtensions
{
    extension(Error error)
    {
        /// <summary>Adds a rule label to the error code and message for easier diagnostics.</summary>
        /// <param name="error">The existing error being enriched.</param>
        /// <param name="label">The rule or context name to append; blank labels leave the original error unchanged.</param>
        /// <returns>The original error when the label is blank, otherwise a labeled business error.</returns>
        public Error WithLabel(string? label)
        {
            if (string.IsNullOrWhiteSpace(label)) return error;
            // Include the rule name in the code so logs can identify which rule produced the error.
            var newCode = $"{error.Code} [{label}]";
            // Include the same context in the message to make the failure understandable to a person.
            var newMessage = $"{error.Message} (Rule: {label})";
            return Error.Business(newCode, newMessage);
        }
    }
}
