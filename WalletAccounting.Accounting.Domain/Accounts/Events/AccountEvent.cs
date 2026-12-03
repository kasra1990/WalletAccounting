

using SharedKernel.Domain.Primitives;
using WalletAccounting.Accounting.Domain.Enums;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Domain.Accounts.Events;

internal sealed record AccountCreatedDomainEvent(
    AccountId AccountId,
    string Code,
    string Name,
    AccountType Type,
    string Currency,
    int AggregateVersion) : DomainEvent(AccountId, AggregateVersion);


internal sealed record AccountDeactivatedDomainEvent(
    AccountId AccountId,
    int AggregateVersion) : DomainEvent(AccountId, AggregateVersion);


internal sealed record AccountActivatedDomainEvent(
    AccountId AccountId,
    int AggregateVersion) : DomainEvent(AccountId, AggregateVersion);


