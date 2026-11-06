using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Enums;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Domain.Wallets.Entities;

/// <summary>
/// It is used for scenarios such as staged withdrawals, purchases, reserve amounts, or foreign payments.
/// </summary>
internal sealed class WalletHoldEntity : EntityBase<Guid>
{
    public WalletId WalletId { get; private set; } = null!;

    public Money Amount { get; private set; } = null!;

    public TransactionReference Reference { get; private set; } = null!;

    public WalletHoldStatus Status { get; private set; }

    public DateTime PlacedOnUtc { get; private set; }

    public DateTime? ReleasedOnUtc { get; private set; }

    public DateTime? CapturedOnUtc { get; private set; }

    public DateTime? ExpiresOnUtc { get; private set; }
    
    // For EF   
    private WalletHoldEntity()
    {
    }


    private WalletHoldEntity(
        Guid id,
        WalletId walletId,
        Money amount,
        TransactionReference reference,
        DateTime placedOnUtc,
        DateTime? expiresOnUtc)
    {
        Id = id;
        WalletId = walletId;
        Amount = amount;
        Reference = reference;
        Status = WalletHoldStatus.Active;
        PlacedOnUtc = placedOnUtc;
        ExpiresOnUtc = expiresOnUtc;
    }

    public static WalletHoldEntity Place(
        WalletId walletId,
        Money amount,
        TransactionReference reference,
        DateTime placedOnUtc,
        DateTime? expiresOnUtc = null)
    {
        
        if (!amount.IsPositive)
            throw new InvalidOperationException("Hold amount must be positive.");

        return new WalletHoldEntity(
            Guid.NewGuid(),
            walletId,
            amount,
            reference,
            placedOnUtc,
            expiresOnUtc);
        
    }

    public void Release(DateTime releasedOnUtc)
    {
        if (Status != WalletHoldStatus.Active)
            throw new InvalidOperationException("Only active holds can be released.");

        Status = WalletHoldStatus.Released;
        ReleasedOnUtc = releasedOnUtc;
    }

    public void Capture(DateTime capturedOnUtc)
    {
        if (Status != WalletHoldStatus.Active)
            throw new InvalidOperationException("Only active holds can be captured.");

        Status = WalletHoldStatus.Captured;
        CapturedOnUtc = capturedOnUtc;
    }


    public override Result EnsureInvariants() =>
        InvariantChain
            .For(this)
            .EnsureValid();
}