using SharedKernel.Domain.Results;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Rules;
using WalletAccounting.Wallet.Domain.Wallets.Rules.Validations;

namespace WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

internal sealed record CurrencyCode
{
    public string Value { get; }

    private CurrencyCode(string value) => Value = value;

    public static Result<CurrencyCode> FromCode(string code) =>
        ValueObjectFactory.Create(code, CurrencyCodeRules.Validate, p => new CurrencyCode(p));

    public static CurrencyCode IRR => new("IRR");
    public static CurrencyCode USD => new("USD");
    public static CurrencyCode EUR => new("EUR");

    public override string ToString() => Value;
}