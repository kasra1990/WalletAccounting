using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Enums;
using WalletAccounting.Wallet.Domain.Wallets.Errors;
using WalletAccounting.Wallet.Domain.Wallets.Events;
using WalletAccounting.Wallet.Domain.Wallets.Rules.Business;
using WalletAccounting.Wallet.Domain.Wallets.Rules.Invariants;
using WalletAccounting.Wallet.Domain.Wallets.Rules.Transitions;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Domain.Wallets.Entities;

internal class WalletAggregate : AuditableAggregateRoot<WalletId>
{
    public Guid UserId { get; private set; }
    public CurrencyCode Currency { get; private set; }
    public Money AvailableBalance { get; private set; }
    public Money HeldBalance { get; private set; }
    public WalletStatus Status { get; private set; }
    public DateTime? ClosedOnUtc { get; private set; }

    private readonly List<WalletTransactionEntity> _transactions = [];
    public IReadOnlyCollection<WalletTransactionEntity> Transactions => _transactions.AsReadOnly();

    private readonly List<WalletHoldEntity> _holds = [];
    public IReadOnlyCollection<WalletHoldEntity> Holds => _holds.AsReadOnly();

    public Money TotalBalance => AvailableBalance + HeldBalance;

    // For EF
    private WalletAggregate()
    {
    }


    public override Result EnsureInvariants() =>
        InvariantChain
            .For(this)
            .Include(new BalanceCanNotNegativeRule())
            .IncludeNested(_transactions.ToArray())
            .IncludeNested(_holds.ToArray())
            .EnsureValid();


    public static WalletAggregate Create(WalletId walletId, Guid userId, string currencyCode, DateTime createdOnUtc)
    {
        var wallet = new WalletAggregate();

        wallet.RaiseEvent(new WalletCreatedDomainEvent(
            walletId,
            userId,
            currencyCode,
            createdOnUtc,
            1)
        );
        return wallet;
    }

    public Result Deposit(Money amount, TransactionReference reference, DateTime occurredOnUtc) =>
        ValidationChain
            .For((amount, reference))
            .Ensure(v => v.amount.IsPositive, WalletErrors.Wallet.DepositAmountMustBePositive)
            .Bind(_ => DomainRuleChain
                .For(this)
                .Transition(new WalletMustBeActiveRule())
                .Transition(new CurrencyMustMatchRule(amount.CurrencyCode))
                .EnsureValid()
            ).Tap(_ => RaiseEvent(new WalletDepositedDomainEvent(
                Id,
                UserId,
                amount.Amount,
                amount.CurrencyCode.Value,
                reference.Value,
                occurredOnUtc,
                Version + 1))
            );


    public Result Withdraw(Money amount, TransactionReference reference, DateTime occurredOnUtc) =>
        ValidationChain
            .For((amount, reference))
            .Ensure(t => t.amount.IsPositive, WalletErrors.Wallet.WithdrawAmountMustBePositive)
            .Bind(_ =>
                DomainRuleChain
                    .For(this)
                    .Transition(new WalletMustBeActiveRule())
                    .Transition(new CurrencyMustMatchRule(amount.CurrencyCode))
                    .Business(new SufficientBalanceRule(amount))
                    .EnsureValid()
            )
            .Tap(_ =>
                RaiseEvent(new WalletWithdrawnDomainEvent(
                    Id,
                    UserId,
                    amount.Amount,
                    amount.CurrencyCode.Value,
                    reference.Value,
                    occurredOnUtc,
                    Version + 1))
            );
    
    
    public Result DebitForTransfer(Money amount, WalletId destinationWalletId, TransactionReference reference,
        DateTime occurredOnUtc) =>
        ValidationChain
            .For(amount)
            .Ensure(a => a.IsPositive, WalletErrors.Wallet.TransferAmountMustBePositive)
            .Bind(_ =>
                DomainRuleChain
                    .For(this)
                    .Transition(new WalletMustBeActiveRule())
                    .Transition(new CurrencyMustMatchRule(amount.CurrencyCode))
                    .Business(new SufficientBalanceRule(amount))
                    .EnsureValid()
            )
            .Tap(_ =>
                RaiseEvent(new WalletTransferDebitedDomainEvent(
                    Id,
                    destinationWalletId.Value,
                    UserId,
                    amount.Amount,
                    amount.CurrencyCode.Value,
                    reference.Value,
                    occurredOnUtc,
                    Version + 1))
            );
    
    public Result CreditForTransfer(Money amount, WalletId sourceWalletId, TransactionReference reference, DateTime occurredOnUtc) =>
        ValidationChain
            .For(amount)
            .Ensure(a => a.IsPositive, WalletErrors.Wallet.TransferAmountMustBePositive)
            .Bind(_ => 
                DomainRuleChain
                    .For(this)
                    .Transition(new WalletMustBeActiveRule())
                    .Transition(new CurrencyMustMatchRule(amount.CurrencyCode))
                    .EnsureValid()
            )
            .Tap(_ => 
                RaiseEvent(new WalletTransferCreditedDomainEvent(
                    Id,
                    sourceWalletId.Value,
                    UserId,
                    amount.Amount,
                    amount.CurrencyCode.Value,
                    reference.Value,
                    occurredOnUtc,
                    Version + 1))
            );
    
    
    public Result PlaceHold(Money amount, TransactionReference reference, DateTime placedOnUtc, DateTime? expiresOnUtc = null) =>
        ValidationChain
            .For(amount)
            .Ensure(a => a.IsPositive, WalletErrors.Wallet.HoldAmountMustBePositive)
            .Bind(_ => 
                DomainRuleChain
                    .For(this)
                    .Transition(new WalletMustBeActiveRule())
                    .Transition(new CurrencyMustMatchRule(amount.CurrencyCode))
                    .Business(new SufficientBalanceRule(amount))
                    .EnsureValid()
            )
            .Tap(_ => 
                RaiseEvent(new WalletHoldPlacedDomainEvent(
                    Id, 
                    Guid.NewGuid(), 
                    UserId, 
                    amount.Amount, 
                    amount.CurrencyCode.Value,
                    reference.Value, 
                    placedOnUtc,
                    expiresOnUtc,
                    Version + 1))
            );
    

    public Result ReleaseHold(Guid holdId, DateTime releasedOnUtc) =>
        DomainRuleChain
            .For(this)
            .Transition(new WalletMustBeActiveRule())
            .Business(new HoldMustExistAndBeActiveRule(holdId))
            .EnsureValid()
            .Tap(_ =>
            {
                var hold = _holds.First(x => x.Id == holdId);
                RaiseEvent(new WalletHoldReleasedDomainEvent(
                    Id,
                    hold.Id,
                    UserId,
                    hold.Amount.Amount,
                    hold.Amount.CurrencyCode.Value,
                    hold.Reference.Value,
                    releasedOnUtc,
                    Version + 1));
            });

    public Result Close(DateTime closedOnUtc) =>
        DomainRuleChain
            .For(this)
            .Transition(new WalletMustBeActiveRule())
            .Business(new WalletBalanceMustBeZeroToCloseRule())
            .EnsureValid()
            .Apply(_ => RaiseEvent(new WalletClosedDomainEvent(Id, closedOnUtc, Version + 1)));

    public Result Suspend() =>
        DomainRuleChain
            .For(this)
            .Transition(new WalletCannotBeClosedRule())
            .EnsureValid()
            .Apply(_ => RaiseEvent(new WalletSuspendedDomainEvent(Id, Version + 1)));

    public Result Activate() =>
        DomainRuleChain
            .For(this)
            .Transition(new WalletCannotBeClosedRule())
            .EnsureValid()
            .Apply(_ => RaiseEvent(new WalletActivatedDomainEvent(Id, Version + 1)));
    


    private void EnsureActive()
    {
        if (Status != WalletStatus.Active)
            throw new InvalidOperationException("Wallet is not active.");
    }


    protected override void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case WalletCreatedDomainEvent e:
                Id =  e.WalletId;
                UserId = e.UserId;
                Currency = CurrencyCode.FromCode(e.Currency).Value;
                AvailableBalance = Money.Zero(Currency);
                HeldBalance = Money.Zero(Currency);
                Status = WalletStatus.Active;
                CreatedOnUtc = e.CreatedOnUtc;
                Version = e.AggregateVersion;
                break;

            case WalletDepositedDomainEvent e:
              
                var depositAmount = Money.Create(e.Amount, Currency).Value;
                var balanceBeforeDeposit = AvailableBalance;
                AvailableBalance += depositAmount;
                Version = e.AggregateVersion;
                _transactions.Add(WalletTransactionEntity.Completed(
                    e.WalletId,
                    WalletTransactionType.Deposit,
                    depositAmount,
                    balanceBeforeDeposit,
                    AvailableBalance,
                    TransactionReference.Create(e.Reference).Value,
                    e.OccurredOnUtc));
                break;

            case WalletWithdrawnDomainEvent e:
                var withdrawAmount = Money.Create(e.Amount, Currency).Value;
                var balanceBeforeWithdraw = AvailableBalance;
                AvailableBalance -= withdrawAmount;
                Version = e.AggregateVersion;
                _transactions.Add(WalletTransactionEntity.Completed(
                    e.WalletId,
                    WalletTransactionType.Withdrawal,
                    withdrawAmount,
                    balanceBeforeWithdraw,
                    AvailableBalance,
                    TransactionReference.Create(e.Reference).Value,
                    e.OccurredOnUtc));
                break;

            case WalletTransferDebitedDomainEvent e:
                var debitAmount = Money.Create(e.Amount, Currency).Value;
                var balanceBeforeDebit = AvailableBalance;
                AvailableBalance -= debitAmount;
                Version = e.AggregateVersion;
                _transactions.Add(WalletTransactionEntity.Completed(
                    e.WalletId,
                    WalletTransactionType.TransferOut,
                    debitAmount,
                    balanceBeforeDebit,
                    AvailableBalance,
                     TransactionReference.Create(e.Reference).Value,
                    e.OccurredOnUtc));
                break;

            case WalletTransferCreditedDomainEvent e:
                var creditAmount = Money.Create(e.Amount, Currency).Value;
                var balanceBeforeCredit = AvailableBalance;
                AvailableBalance += creditAmount;
                Version = e.AggregateVersion;
                _transactions.Add(WalletTransactionEntity.Completed(
                    e.WalletId,
                    WalletTransactionType.TransferIn,
                    creditAmount,
                    balanceBeforeCredit,
                    AvailableBalance,
                    TransactionReference.Create(e.Reference).Value,
                    e.OccurredOnUtc));
                break;

            case WalletHoldPlacedDomainEvent e:
                var holdAmount = Money.Create(e.Amount, Currency).Value;
                var balanceBeforeHold = AvailableBalance;
                Version = e.AggregateVersion;
                AvailableBalance -= holdAmount;
                HeldBalance += holdAmount;

                var hold = WalletHoldEntity.Place(
                    e.WalletId,
                    holdAmount,
                    TransactionReference.Create(e.Reference).Value,
                    e.PlacedOnUtc,
                    e.ExpiresOnUtc);
                _holds.Add(hold);

                _transactions.Add(WalletTransactionEntity.Completed(
                    e.WalletId,
                    WalletTransactionType.Hold,
                    holdAmount,
                    balanceBeforeHold,
                    AvailableBalance,
                    TransactionReference.Create(e.Reference).Value,
                    e.PlacedOnUtc));
                break;

            case WalletHoldReleasedDomainEvent e:
                var targetHold = _holds.First(h => h.Id == e.HoldId);
                var balanceBeforeRelease = AvailableBalance;
                Version = e.AggregateVersion;
                targetHold.Release(e.ReleasedOnUtc);
                HeldBalance -= targetHold.Amount;
                AvailableBalance += targetHold.Amount;

                _transactions.Add(WalletTransactionEntity.Completed(
                    e.WalletId,
                    WalletTransactionType.HoldRelease,
                    targetHold.Amount,
                    balanceBeforeRelease,
                    AvailableBalance,
                    targetHold.Reference,
                    e.ReleasedOnUtc));
                break;

            case WalletClosedDomainEvent e:
                Status = WalletStatus.Closed;
                Version = e.AggregateVersion;
                ClosedOnUtc = e.ClosedOnUtc;
                break;

            case WalletSuspendedDomainEvent e:
                Status = WalletStatus.Suspended;
                Version = e.AggregateVersion;
                break;

            case WalletActivatedDomainEvent e:
                Version = e.AggregateVersion;
                Status = WalletStatus.Active;
                break;

            default:
                throw new NotImplementedException($"Apply case for event {@event.GetType().Name} not implemented");
        }
    }
}