using SharedKernel.Domain.Primitives;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Domain.Wallets.Events;

internal sealed record WalletCreatedDomainEvent(
    WalletId WalletId,
    Guid UserId,
    string Currency,
    DateTime CreatedOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletActivatedDomainEvent(
    WalletId WalletId,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletSuspendedDomainEvent(
    WalletId WalletId, 
    int AggregateVersion) :DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletClosedDomainEvent(
    WalletId WalletId,
    DateTime ClosedOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletDepositedDomainEvent(
    WalletId WalletId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);


internal sealed record WalletWithdrawnDomainEvent(
    WalletId WalletId,
    Guid UserId,
    decimal Amount,
    string Currency,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletTransferDebitedDomainEvent(
    WalletId WalletId,
    Guid DestinationWalletId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletTransferCreditedDomainEvent(
    WalletId WalletId,
    Guid SourceWalletId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletHoldPlacedDomainEvent(
    WalletId WalletId,
    Guid HoldId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime PlacedOnUtc,
    DateTime? ExpiresOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletHoldReleasedDomainEvent(
    WalletId WalletId,
    Guid HoldId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime ReleasedOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
    
internal sealed record WalletHoldConsumedDomainEvent(
    WalletId WalletId,
    Guid HoldId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime ConsumedOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);