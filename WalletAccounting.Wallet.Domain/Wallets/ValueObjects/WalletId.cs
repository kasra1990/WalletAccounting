using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

internal record WalletId : IdBase<Guid>
{
    private WalletId(Guid id) : base(id) { }

    public static Result<WalletId> Create(Guid value) =>
        ValidationChain
            .For(value)
            .Ensure(v => GuidRules.IsNotEmpty(v), WalletErrors.Id.Empty)
            .Map(v=>new WalletId(v));
}