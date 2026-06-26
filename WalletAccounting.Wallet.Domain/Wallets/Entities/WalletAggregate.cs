using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;

namespace WalletAccounting.Wallet.Domain.Wallets.Entities;

internal class WalletAggregate:AggregateRoot<Guid>
{
    public override Result EnsureInvariants()
    {
        throw new NotImplementedException();
    }

    protected override void Apply(IDomainEvent @event)
    {
        throw new NotImplementedException();
    }
}