using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Enums;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Domain.Entities;

internal sealed class JournalEntryLineEntity : EntityBase<Guid>
{
    public AccountId AccountId { get; private set; } = null!;
    public Money Amount { get; private set; } = null!;
    public EntryDirection Direction { get; private set; }
    public string? Description { get; private set; }

    private JournalEntryLineEntity()
    {
    } // For EF Core

    private JournalEntryLineEntity(
        Guid id,
        AccountId accountId,
        Money amount,
        EntryDirection direction,
        string? description)
    {
        Id = id;
        AccountId = accountId;
        Amount = amount;
        Direction = direction;
        Description = description;
    }

    public static JournalEntryLineEntity Create(
        AccountId accountId,
        Money amount,
        EntryDirection direction,
        string? description) => new(
        Guid.NewGuid(),
        accountId,
        amount,
        direction,
        description);

    public override Result EnsureInvariants() =>
        InvariantChain
            .For(this)
            .EnsureValid();
}