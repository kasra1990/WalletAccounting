using SharedKernel.Domain.Errors;

namespace WalletAccounting.Accounting.Domain.Accounts.Errors;

internal static partial class AccountErrors
{
    public static class Account
    {
        public static readonly Error CodeRequired = Error.Validation(
            "Account.CodeRequired",
            "Account code is required."
        );
        
        public static readonly Error InvalidCodeLength = Error.Validation(
            "Account.InvalidCodeLength",
            "Account invalid code length."
        );
        
        public static readonly Error AlreadyInactive = Error.Validation(
            "Account.AlreadyInactive",
            "Account already inactive."
        );
        
        public static readonly Error AlreadyActive = Error.Validation(
            "Account.AlreadyActive",
            "Account already active."
        );
    }
}



    