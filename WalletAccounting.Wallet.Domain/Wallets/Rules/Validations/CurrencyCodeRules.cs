using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Validations;

internal class CurrencyCodeRules : IValueObjectRules<string>
{
    private CurrencyCodeRules()
    {
    }

    private const int CurrencyLength = 3;


    public static Result<string> Validate(string value) =>
        ValidationChain
            .For(value)
            .Ensure(StringRules.IsNotEmpty, WalletErrors.CurrencyCode.Empty)
            .Ensure(v => StringRules.IsLength(v, CurrencyLength), WalletErrors.CurrencyCode.Length(CurrencyLength));
}