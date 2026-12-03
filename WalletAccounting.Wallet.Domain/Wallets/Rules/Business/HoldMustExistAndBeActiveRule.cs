using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Invariant;
using WalletAccounting.Wallet.Domain.Wallets.Entities;
using WalletAccounting.Wallet.Domain.Wallets.Enums;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Business;

internal sealed class HoldMustExistAndBeActiveRule(Guid holdId) : ICheckRule<WalletAggregate>
{
    public Error Error => WalletErrors.Wallet.HoldNotFoundOrInactive;


    public bool IsBroken(WalletAggregate entity) =>
        entity.Holds.Any(x => x.Id == holdId && x.Status == WalletHoldStatus.Active);
}