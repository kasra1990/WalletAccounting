using FluentValidation;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

namespace WalletAccounting.Wallet.Presentation.CommandsValidator;

public class ReleaseHoldCommandValidator:AbstractValidator<ReleaseHoldCommand>
{
    public ReleaseHoldCommandValidator()
    {
        RuleFor(m => m.WalletId).NotEmpty();
        RuleFor(m => m.HoldId).NotEmpty();
    }
}