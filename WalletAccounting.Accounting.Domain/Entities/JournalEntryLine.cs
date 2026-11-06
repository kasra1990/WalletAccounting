using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Enums;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Domain.Entities;

internal sealed class JournalEntryLine:EntityBase<Guid>
{
    public AccountId AccountId { get; private set; } = null!;
    public Money Amount { get; private set; } = null!;
    public EntryDirection Direction { get; private set; }
    public string? Description { get; private set; }
    
    private JournalEntryLine() { } // For EF Core
    
    internal JournalEntryLine(
        Guid id,
        AccountId accountId,
        Money amount,
        EntryDirection direction,
        string? description)
    {
        Id = id;
        AccountId = accountId ?? throw new ArgumentNullException(nameof(accountId));
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        Direction = direction;
        Description = description;
    }
    
    public override Result EnsureInvariants()
    {
        throw new NotImplementedException();
    }
}