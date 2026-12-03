using SharedKernel.Domain.Errors;

namespace WalletAccounting.Accounting.Domain.JournalEntries.Errors;

internal static partial class AccountErrors
{
    public static class JournalEntry
    {
        public static readonly Error LineAmountMustBePositive = Error.Validation(
            "JournalEntry.LineAmountMustBePositive",
            "Line amount must be positive"
        );
        
        public static readonly Error NoBalanced = Error.Validation(
            "JournalEntry.NotBalanced",
            "Journal entry is not balanced"
        );
        
        public static readonly Error AlreadyPosted = Error.Validation(
            "JournalEntry.AlreadyPosted",
            "Journal entry is already posted"
        );
        
        public static readonly Error AtLeastTwoLinesRequired = Error.Validation(
            "JournalEntry.AtLeastTwoLinesRequired",
            "Journal entry at least two lines required"
        );
        
    }
}

