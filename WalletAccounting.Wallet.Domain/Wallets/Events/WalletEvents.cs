using SharedKernel.Domain.Primitives;

namespace WalletAccounting.Wallet.Domain.Wallets.Events;

internal sealed record WalletCreatedDomainEvent(
    Guid WalletId,
    Guid UserId,
    string Currency,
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
    
internal sealed record WalletTransferCompletedDomainEvent(
    Guid SourceWalletId,
    Guid DestinationWalletId,
    Guid SourceUserId,
    Guid DestinationUserId,
    decimal Amount,
    string Currency,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(SourceWalletId, AggregateVersion);
    
internal sealed record WalletHoldPlacedDomainEvent(
    Guid WalletId,
    Guid HoldId,
    Guid UserId,
    decimal Amount,
    string Currency,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);
    
internal sealed record WalletHoldReleasedDomainEvent(
    Guid WalletId,
    Guid HoldId,
    Guid UserId,
    decimal Amount,
    string Currency,
    string Reference,
    DateTime OccurredOnUtc,
    int AggregateVersion) : DomainEvent(WalletId, AggregateVersion);