using FluentValidation;
using Framework.Presentation.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace WalletAccounting.Wallet.Presentation;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddWalletPresentationServices()
        {
            return services
                .AddValidatorsFromAssembly(AssemblyReference.Reference)
                .AddEndpoints(AssemblyReference.Reference)
                .AddProblemDetails();
        }
    }
}