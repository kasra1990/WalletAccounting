using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Enums;
using WalletAccounting.Accounting.Domain.Events;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Domain.Entities;

internal sealed class JournalEntryAggregate : AggregateRoot<JournalEntryId>
{
    public string ReferenceNumber { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public DateTime PostedOnUtc { get; private set; }
    public bool IsPosted { get; private set; }

    private readonly List<JournalEntryLine> _lines = [];
    public IReadOnlyCollection<JournalEntryLine> Lines => _lines.AsReadOnly();

    // For EF Core
    private JournalEntryAggregate()
    {
    }


    public static JournalEntryAggregate Create(
        JournalEntryId journalEntryId,
        string referenceNumber,
        string description,
        DateTime postedOnUtc)
    {
        var journalEntry = new JournalEntryAggregate();
        journalEntry.RaiseEvent(new JournalEntryCreatedDomainEvent(
            journalEntryId,
            referenceNumber,
            description,
            postedOnUtc,
            false,
            1
        ));
        return journalEntry;
    }

    public void AddLine(AccountId accountId, Money amount, EntryDirection direction, string? description = null)
    {
        // ValidationChain
        //     .For((IsPosted))
        //     .Ensure()
        if (IsPosted)
            throw new InvalidOperationException("Cannot modify a posted journal entry.");

        if (amount is not { IsPositive: true })
            throw new ArgumentException("Line amount must be positive.", nameof(amount));

        // بررسی یکسان بودن ارز در صورت نیاز (اگر سیستم چند ارزی است)

        var line = new JournalEntryLine(
            Guid.NewGuid(),
            accountId,
            amount,
            direction,
            description);

        _lines.Add(line);
    }

    // public void Post()
    // {
    //     if (IsPosted)
    //         throw new InvalidOperationException("Journal entry is already posted.");
    //
    //     if (_lines.Count < 2)
    //         throw new InvalidOperationException("A journal entry must have at least two lines.");
    //
    //     // بررسی قانون تراز (مجموع بدهکاران == مجموع بستانکاران)
    //     var totalDebits = _lines
    //         .Where(l => l.Direction == EntryDirection.Debit)
    //         .Sum(l => l.Amount.Amount); // فرض بر این است که Amount یک Value Object با پراپرتی decimal Amount است
    //
    //     var totalCredits = _lines
    //         .Where(l => l.Direction == EntryDirection.Credit)
    //         .Sum(l => l.Amount.Amount);
    //
    //     if (totalDebits != totalCredits)
    //         throw new InvalidOperationException(
    //             $"Journal entry is not balanced. Total Debits: {totalDebits}, Total Credits: {totalCredits}");
    //
    //     IsPosted = true;
    //
    //     // انتشار Domain Event مربوط به ثبت سند (مثلاً JournalEntryPostedDomainEvent)
    // }

    public override Result EnsureInvariants() =>
        InvariantChain
            .For(this)
            .EnsureValid();


    protected override void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case JournalEntryCreatedDomainEvent e:
                ReferenceNumber = e.ReferenceNumber;
                Description = e.Description;
                PostedOnUtc = e.PostedOnUtc;
                IsPosted = e.IsPosted;
                break;
        }
    }
}