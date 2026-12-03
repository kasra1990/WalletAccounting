using SharedKernel.Domain.Errors;

namespace WalletAccounting.Accounting.Domain.JournalEntries.Errors;

internal static partial class AccountErrors
{
    public static class Id
    {
        public static readonly Error Empty = Error.Validation(
            "Account.Id.Empty",
            "Account id cannot be empty."
        );
        public static readonly Error NotFound = Error.NotFound(
            "Account.Id.NotFound",
            "Account id not found."
        );
    }
}