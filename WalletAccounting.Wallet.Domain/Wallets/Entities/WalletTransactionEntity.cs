using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Enums;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Domain.Wallets.Entities;

/// <summary>
/// This Entity keeps a history of the Wallet's financial movements.
/// </summary>
internal sealed class WalletTransactionEntity : EntityBase<Guid>
{
    public WalletId WalletId { get; private set; } = null!;
    public WalletTransactionType Type { get; private set; }
    public Money Amount { get; private set; }
    public Money BalanceBefore { get; private set; }
    public Money BalanceAfter { get; private set; }
    public TransactionReference Reference { get; private set; }
    public WalletTransactionStatus Status { get; private set; }
    public DateTime OccurredOnUtc { get; private set; }

    // For EF
    private WalletTransactionEntity()
    {
    }

    private WalletTransactionEntity(
        Guid id,
        WalletId walletId,
        WalletTransactionType type,
        Money amount,
        Money balanceBefore,
        Money balanceAfter,
        TransactionReference reference,
        WalletTransactionStatus status,
        DateTime occurredOnUtc
    )
    {
        Id = id;
        WalletId = walletId;
        Type = type;
        Amount = amount;
        BalanceBefore = balanceBefore;
        BalanceAfter = balanceAfter;
        Reference = reference;
        Status = status;
        OccurredOnUtc = occurredOnUtc;
    }

    public static WalletTransactionEntity Completed(
        WalletId walletId,
        WalletTransactionType type,
        Money amount,
        Money balanceBefore,
        Money balanceAfter,
        TransactionReference reference,
        DateTime occurredOnUtc) => new(
        Guid.NewGuid(),
        walletId,
        type,
        amount,
        balanceBefore,
        balanceAfter,
        reference,
        WalletTransactionStatus.Completed,
        occurredOnUtc);


    public override Result EnsureInvariants() =>
        InvariantChain
            .For(this)
            .EnsureValid();
}