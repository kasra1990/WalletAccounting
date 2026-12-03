using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Entities;
using WalletAccounting.Accounting.Domain.Enums;
using WalletAccounting.Accounting.Domain.Events;
using WalletAccounting.Accounting.Domain.JournalEntries.Errors;
using WalletAccounting.Accounting.Domain.JournalEntries.Rules.Business;
using WalletAccounting.Accounting.Domain.JournalEntries.ValueObjects;
using WalletAccounting.Accounting.Domain.Rules.Transitions;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Domain.JournalEntries.Entities;

internal sealed class JournalEntryAggregate : AggregateRoot<JournalEntryId>
{
    public string ReferenceNumber { get; private set; } = null!;
    public CurrencyCode Currency { get; private set; }

    public string Description { get; private set; } = null!;
    public DateTime PostedOnUtc { get; private set; }
    public bool IsPosted { get; private set; }

    private readonly List<JournalEntryLineEntity> _lines = [];
    public IReadOnlyCollection<JournalEntryLineEntity> Lines => _lines.AsReadOnly();

    // For EF Core
    private JournalEntryAggregate()
    {
    }


    public static JournalEntryAggregate Create(
        JournalEntryId journalEntryId,
        string referenceNumber,
        CurrencyCode currency,
        string description,
        DateTime postedOnUtc)
    {
        var journalEntry = new JournalEntryAggregate();
        journalEntry.RaiseEvent(new JournalEntryCreatedDomainEvent(
            journalEntryId,
            referenceNumber,
            currency,
            description,
            postedOnUtc,
            false,
            1
        ));
        return journalEntry;
    }

    public Result AddLine(
        AccountId accountId,
        Money amount,
        EntryDirection direction,
        string? description = null)
    {
        return ValidationChain
            .For((accountId, amount))
            .Ensure(v => v.amount.IsPositive, AccountErrors.JournalEntry.LineAmountMustBePositive)
            .Bind(_ => DomainRuleChain
                .For(this)
                .Transition(new CurrencyMustMatchRule(amount.CurrencyCode))
                .EnsureValid()
            ).Tap(_ => RaiseEvent(new JournalEntryAddLineDomainEvent(
                Id,
                accountId,
                amount.Amount,
                amount.CurrencyCode.Value,
                direction,
                description,
                Version + 1))
            );
    }

    public Result Post(DateTime postedOnUtc)
    {
        return ValidationChain
            .For(this)
            .Ensure(v => !v.IsPosted, AccountErrors.JournalEntry.AlreadyPosted)
            .Ensure(v => v._lines.Count >= 2, AccountErrors.JournalEntry.AtLeastTwoLinesRequired)
            .Bind(_ => DomainRuleChain
                .For(this)
                .Business(new JournalEntryMustBeBalancedRule())
                .EnsureValid()
            ).Tap(_ => RaiseEvent(new JournalEntryPostedDomainEvent(
                Id,
                postedOnUtc,
                Version + 1)));
    }

    public override Result EnsureInvariants() =>
        InvariantChain
            .For(this)
            .IncludeNested(_lines.ToArray())
            .EnsureValid();


    protected override void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case JournalEntryCreatedDomainEvent e:
                ReferenceNumber = e.ReferenceNumber;
                Description = e.Description;
                Currency = e.Currency;
                PostedOnUtc = e.PostedOnUtc;
                IsPosted = e.IsPosted;
                break;
            case JournalEntryAddLineDomainEvent e:
                var amount = Money.Create(e.Amount, Currency).Value;
                _lines.Add(JournalEntryLineEntity.Create(
                    e.AccountId,
                    amount,
                    e.Direction,
                    e.Description
                ));
                break;
            case JournalEntryPostedDomainEvent e:
                IsPosted = true;
                PostedOnUtc = e.PostedOnUtc;
                Version = e.AggregateVersion;
                break;
        }
    }
}