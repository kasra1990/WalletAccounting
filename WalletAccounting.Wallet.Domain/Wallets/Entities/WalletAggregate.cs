using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Domain.Wallets.Enums;
using WalletAccounting.Wallet.Domain.Wallets.Events;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Domain.Wallets.Entities;

internal class WalletAggregate : AggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public CurrencyCode Currency { get; private set; }
    public Money AvailableBalance { get; private set; }
    public Money HeldBalance { get; private set; }
    public WalletStatus Status { get; private set; }
    public DateTime CreatedOnUtc { get; private set; }
    public DateTime? ClosedOnUtc { get; private set; }
    public byte[] RowVersion { get; private set; }

    private readonly List<WalletTransactionEntity> _transactions = [];
    public IReadOnlyCollection<WalletTransactionEntity> Transactions => _transactions.AsReadOnly();

    private readonly List<WalletHoldEntity> _holds = [];
    public IReadOnlyCollection<WalletHoldEntity> Holds => _holds.AsReadOnly();

    public Money TotalBalance => AvailableBalance + HeldBalance;

    private WalletAggregate(){}

    private WalletAggregate(Guid id, Guid userId, CurrencyCode currency, DateTime createdOnUtc)
    {
        Id = id;
        UserId = userId;
        Currency = currency;
        AvailableBalance = Money.Zero(currency);
        HeldBalance = Money.Zero(currency);
        Status = WalletStatus.Active;
        CreatedOnUtc = createdOnUtc;
    }
    
        public void Deposit(Money amount, TransactionReference reference, DateTime occurredOnUtc)
    {
        EnsureActive();
        EnsureWalletCurrency(amount);

        if (!amount.IsPositive)
            throw new InvalidOperationException("Deposit amount must be positive.");

        var balanceBefore = AvailableBalance;

        AvailableBalance += amount;

        AddTransaction(
            WalletTransactionType.Deposit,
            amount,
            balanceBefore,
            AvailableBalance,
            reference,
            occurredOnUtc);

        AddDomainEvent(new WalletDepositedDomainEvent(Id, UserId, amount.Amount, amount.Currency.Code, reference.Value, occurredOnUtc));
    }

    public void Withdraw(Money amount, TransactionReference reference, DateTime occurredOnUtc)
    {
        EnsureActive();
        EnsureWalletCurrency(amount);

        if (!amount.IsPositive)
            throw new InvalidOperationException("Withdrawal amount must be positive.");

        if (!AvailableBalance.IsGreaterThanOrEqual(amount))
            throw new InvalidOperationException("Insufficient available balance.");

        var balanceBefore = AvailableBalance;

        AvailableBalance -= amount;

        AddTransaction(
            WalletTransactionType.Withdrawal,
            amount,
            balanceBefore,
            AvailableBalance,
            reference,
            occurredOnUtc);

        AddDomainEvent(new WalletWithdrawnDomainEvent(Id, UserId, amount.Amount, amount.Currency.Code, reference.Value, occurredOnUtc));
    }

    public void TransferTo(WalletAggregate destinationWallet, Money amount, TransactionReference reference, DateTime occurredOnUtc)
    {
        if (destinationWallet is null)
            throw new ArgumentNullException(nameof(destinationWallet));

        EnsureActive();
        destinationWallet.EnsureActive();

        EnsureWalletCurrency(amount);
        destinationWallet.EnsureWalletCurrency(amount);

        if (Id == destinationWallet.Id)
            throw new InvalidOperationException("Cannot transfer to the same wallet.");

        if (!AvailableBalance.IsGreaterThanOrEqual(amount))
            throw new InvalidOperationException("Insufficient available balance.");

        var sourceBalanceBefore = AvailableBalance;
        var destinationBalanceBefore = destinationWallet.AvailableBalance;

        AvailableBalance -= amount;
        destinationWallet.AvailableBalance += amount;

        AddTransaction(
            WalletTransactionType.TransferOut,
            amount,
            sourceBalanceBefore,
            AvailableBalance,
            reference,
            occurredOnUtc);

        destinationWallet.AddTransaction(
            WalletTransactionType.TransferIn,
            amount,
            destinationBalanceBefore,
            destinationWallet.AvailableBalance,
            reference,
            occurredOnUtc);

        AddDomainEvent(new WalletTransferCompletedDomainEvent(
            Id,
            destinationWallet.Id,
            UserId,
            destinationWallet.UserId,
            amount.Amount,
            amount.CurrencyCode.Value,
            reference.Value,
            occurredOnUtc));
    }

    public WalletHoldEntity PlaceHold(Money amount, TransactionReference reference, DateTime placedOnUtc, DateTime? expiresOnUtc = null)
    {
        EnsureActive();
        EnsureWalletCurrency(amount);

        if (!amount.IsPositive)
            throw new InvalidOperationException("Hold amount must be positive.");

        if (!AvailableBalance.IsGreaterThanOrEqual(amount))
            throw new InvalidOperationException("Insufficient available balance.");

        var balanceBefore = AvailableBalance;

        AvailableBalance -= amount;
        HeldBalance += amount;

        var hold = WalletHoldEntity.Place(Id, amount, reference, placedOnUtc, expiresOnUtc);
        _holds.Add(hold);

        AddTransaction(
            WalletTransactionType.Hold,
            amount,
            balanceBefore,
            AvailableBalance,
            reference,
            placedOnUtc);

        AddDomainEvent(new WalletHoldPlacedDomainEvent(Id, hold.Id, UserId, amount.Amount, amount.Currency.Code, reference.Value, placedOnUtc));

        return hold;
    }

    public void ReleaseHold(Guid holdId, DateTime releasedOnUtc)
    {
        EnsureActive();

        var hold = _holds.SingleOrDefault(x => x.Id == holdId);

        if (hold is null)
            throw new InvalidOperationException("Hold was not found.");

        if (hold.Status != WalletHoldStatus.Active)
            throw new InvalidOperationException("Only active holds can be released.");

        var balanceBefore = AvailableBalance;

        hold.Release(releasedOnUtc);

        HeldBalance -= hold.Amount;
        AvailableBalance += hold.Amount;

        AddTransaction(
            WalletTransactionType.HoldRelease,
            hold.Amount,
            balanceBefore,
            AvailableBalance,
            hold.Reference,
            releasedOnUtc);

        AddDomainEvent(new WalletHoldReleasedDomainEvent(Id, hold.Id, UserId, hold.Amount.Amount, hold.Amount.CurrencyCode.Code, hold.Reference.Value, releasedOnUtc));
    }

    public void Close(DateTime closedOnUtc)
    {
        EnsureActive();

        if (!AvailableBalance.IsZero || !HeldBalance.IsZero)
            throw new InvalidOperationException("Wallet balance must be zero before closing.");

        Status = WalletStatus.Closed;
        ClosedOnUtc = closedOnUtc;
    }

    public void Suspend()
    {
        EnsureNotClosed();

        Status = WalletStatus.Suspended;
    }

    public void Activate()
    {
        EnsureNotClosed();

        Status = WalletStatus.Active;
    }

    private void AddTransaction(
        WalletTransactionType type,
        Money amount,
        Money balanceBefore,
        Money balanceAfter,
        TransactionReference reference,
        DateTime occurredOnUtc)
    {
        var transaction = WalletTransactionEntity.Completed(
            Id,
            type,
            amount,
            balanceBefore,
            balanceAfter,
            reference,
            occurredOnUtc);

        _transactions.Add(transaction);
    }

    private void EnsureActive()
    {
        if (Status != WalletStatus.Active)
            throw new InvalidOperationException("Wallet is not active.");
    }

    private void EnsureNotClosed()
    {
        if (Status == WalletStatus.Closed)
            throw new InvalidOperationException("Wallet is closed.");
    }

    private void EnsureWalletCurrency(Money money)
    {
        if (Currency != money.CurrencyCode)
            throw new InvalidOperationException("Money currency does not match wallet currency.");
    }

    public override Result EnsureInvariants()
    {
        throw new NotImplementedException();
    }

    protected override void Apply(IDomainEvent @event)
    {
        throw new NotImplementedException();
    }
}