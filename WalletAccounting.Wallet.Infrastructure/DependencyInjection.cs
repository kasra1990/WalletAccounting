using Framework.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions.Identity;

namespace WalletAccounting.Wallet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddWalletInfrastructure(this IServiceCollection services)
        => services
            .AddSingleton<IIdGenerator<Guid>, GuidGenerator>();
}