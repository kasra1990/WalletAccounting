using SharedKernel.Domain.Primitives;

namespace WalletAccounting.Wallet.Domain.Wallets.Events;

internal sealed record WalletCreatedDomainEvent(
    Guid WalletId,
    Guid UserId,
    string Currency,
    DateTime CreatedOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletActivatedDomainEvent(
    Guid WalletId,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletSuspendedDomainEvent(
    Guid WalletId, 
    int AggregateVersion) :DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletClosedDomainEvent(
    Guid WalletId,
    DateTime ClosedOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletDepositedDomainEvent(
    Guid WalletId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);


internal sealed record WalletWithdrawnDomainEvent(
    Guid WalletId,
    Guid UserId,
    decimal Amount,
    string Currency,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletTransferDebitedDomainEvent(
    Guid WalletId,
    Guid DestinationWalletId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletTransferCreditedDomainEvent(
    Guid WalletId,
    Guid SourceWalletId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletHoldPlacedDomainEvent(
    Guid WalletId,
    Guid HoldId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime PlacedOnUtc,
    DateTime? ExpiresOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);

internal sealed record WalletHoldReleasedDomainEvent(
    Guid WalletId,
    Guid HoldId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime ReleasedOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
    
internal sealed record WalletHoldConsumedDomainEvent(
    Guid WalletId,
    Guid HoldId,
    Guid UserId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime ConsumedOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);