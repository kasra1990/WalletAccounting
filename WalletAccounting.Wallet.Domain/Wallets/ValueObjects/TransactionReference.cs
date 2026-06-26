using SharedKernel.Domain.Results;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Rules;
using WalletAccounting.Wallet.Domain.Wallets.Rules.Validations;

namespace WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

/// <summary>
/// Each financial transaction must have a unique reference.
/// </summary>
internal sealed record TransactionReference
{
    public string Value { get; set; }

    private TransactionReference(string value) => Value = value;

    public override string ToString() => Value;

    public static Result<TransactionReference> Create(string value) =>
        ValueObjectFactory.Create(value, TransactionReferenceRules.Validate, p => new TransactionReference(value));
}