using FluentValidation;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.CommandsValidator;

public class PlaceHoldCommandCommandValidator:AbstractValidator<PlaceHoldCommandCommand>
{
    public PlaceHoldCommandCommandValidator()
    {
        RuleFor(x => x.WalletId)
            .NotEmpty().WithMessage("WalletId is required.");
        
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than zero.");
        
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("CurrencyCode is required.");
        
        RuleFor(x => x.Reference)
            .NotEmpty().WithMessage("Reference is required.");
        
        RuleFor(x => x.ExpiresOnUtc)
            .NotEmpty().WithMessage("Expires DateTime is required.");
    }
}