using FluentValidation;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

namespace WalletAccounting.Wallet.Presentation.CommandsValidator;

public class CreateWalletCommandValidator:AbstractValidator<CreateWalletCommand>
{
    public CreateWalletCommandValidator()
    {
        RuleFor(p => p.UserId)
            .NotEmpty().WithMessage("UserId is required");

        RuleFor(p => p.CurrencyCode)
            .NotEmpty().WithMessage("CurrencyCode is required");
    }
}