using FluentValidation;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.CommandsValidator;

public class WithdrawMoneyCommandValidator:AbstractValidator<WithdrawMoneyCommand>
{
    public WithdrawMoneyCommandValidator()
    {
        RuleFor(x => x.WalletId).NotEmpty().WithMessage("WalletId is required");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than 0");
        RuleFor(x => x.CurrencyCode).NotEmpty().WithMessage("CurrencyCode is required");
        RuleFor(x => x.Reference).NotEmpty().WithMessage("Reference is required");
    }
}