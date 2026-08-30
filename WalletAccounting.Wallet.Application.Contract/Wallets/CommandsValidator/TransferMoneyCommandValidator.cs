using FluentValidation;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.CommandsValidator;

public class TransferMoneyCommandValidator:AbstractValidator<TransferMoneyCommand>
{
    public TransferMoneyCommandValidator()
    {
        RuleFor(x => x.SourceWalletId)
            .NotEmpty().WithMessage("WalletId is required");
        
        RuleFor(x => x.DestinationWalletId)
            .NotEmpty().WithMessage("WalletId for destination is required");
        
        RuleFor(x => x.SourceWalletId)
            .NotEqual(x => x.DestinationWalletId).WithMessage("The source and destination wallets cannot be the same.");
        
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("The transfer amount must be greater than zero.");
        
        RuleFor(x => x.Reference)
            .NotEmpty().WithMessage("Tracking number is required.");
    }
}