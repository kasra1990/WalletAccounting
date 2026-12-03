using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Enums;
using WalletAccounting.Accounting.Domain.JournalEntries.ValueObjects;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Domain.Events;

internal sealed record JournalEntryCreatedDomainEvent(
    JournalEntryId JournalEntryId,
    string ReferenceNumber,
    CurrencyCode Currency,
    string Description,
    DateTime PostedOnUtc,
    bool IsPosted,
    int AggregateVersion) : DomainEvent(JournalEntryId, AggregateVersion);


internal sealed record JournalEntryAddLineDomainEvent(
    JournalEntryId JournalEntryId,
    AccountId AccountId,
    decimal Amount,
    string CurrencyCode,
    EntryDirection Direction,
    string? Description,
    int AggregateVersion
) : DomainEvent(JournalEntryId, AggregateVersion);

internal sealed record JournalEntryPostedDomainEvent(
    JournalEntryId JournalEntryId,
    DateTime PostedOnUtc,
    int AggregateVersion
) : DomainEvent(JournalEntryId, AggregateVersion);

// internal sealed record WalletActivatedDomainEvent(
//     WalletId WalletId,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
//
// internal sealed record WalletSuspendedDomainEvent(
//     WalletId WalletId, 
//     int AggregateVersion) :DomainEvent(WalletId, AggregateVersion);
//
// internal sealed record WalletClosedDomainEvent(
//     WalletId WalletId,
//     DateTime ClosedOnUtc,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
//
// internal sealed record WalletDepositedDomainEvent(
//     WalletId WalletId,
//     Guid UserId,
//     decimal Amount,
//     string CurrencyCode,
//     string Reference,
//     DateTime OccurredOnUtc,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
//
//
// internal sealed record WalletWithdrawnDomainEvent(
//     WalletId WalletId,
//     Guid UserId,
//     decimal Amount,
//     string Currency,
//     string Reference,
//     DateTime OccurredOnUtc,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
//
// internal sealed record WalletTransferDebitedDomainEvent(
//     WalletId WalletId,
//     Guid DestinationWalletId,
//     Guid UserId,
//     decimal Amount,
//     string CurrencyCode,
//     string Reference,
//     DateTime OccurredOnUtc,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
//
// internal sealed record WalletTransferCreditedDomainEvent(
//     WalletId WalletId,
//     Guid SourceWalletId,
//     Guid UserId,
//     decimal Amount,
//     string CurrencyCode,
//     string Reference,
//     DateTime OccurredOnUtc,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
//
// internal sealed record WalletHoldPlacedDomainEvent(
//     WalletId WalletId,
//     Guid HoldId,
//     Guid UserId,
//     decimal Amount,
//     string CurrencyCode,
//     string Reference,
//     DateTime PlacedOnUtc,
//     DateTime? ExpiresOnUtc,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
//
// internal sealed record WalletHoldReleasedDomainEvent(
//     WalletId WalletId,
//     Guid HoldId,
//     Guid UserId,
//     decimal Amount,
//     string CurrencyCode,
//     string Reference,
//     DateTime ReleasedOnUtc,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
//     
// internal sealed record WalletHoldConsumedDomainEvent(
//     WalletId WalletId,
//     Guid HoldId,
//     Guid UserId,
//     decimal Amount,
//     string CurrencyCode,
//     string Reference,
//     DateTime ConsumedOnUtc,
//     int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);