using SharedKernel.Domain.Errors;

namespace WalletAccounting.Accounting.Domain.JournalEntries.Errors;

internal static partial class AccountErrors
{
    public static class EntryId
    {
        public static readonly Error Empty = Error.Validation(
            "Account.EntryId.Empty",
            "Account EntryId cannot be empty."
        );
        public static readonly Error NotFound = Error.NotFound(
            "Account.EntryId.NotFound",
            "Account EntryId not found."
        );
    }
}