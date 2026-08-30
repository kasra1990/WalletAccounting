using Framework.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions.Identity;
using WalletAccounting.Wallet.Domain.Wallets;
using WalletAccounting.Wallet.Infrastructure.Wallets;
using WalletAccounting.Wallet.Infrastructure.Wallets.Repositories;

namespace WalletAccounting.Wallet.Infrastructure;

public static class WalletInfrastructureExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddServices(IConfiguration configuration)
        {
            services.AddDbContext<WalletDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services
                .AddSingleton<IIdGenerator<Guid>, GuidGenerator>()
                .AddScoped<IWalletRepository, WalletRepository>();

            return services;
        }
    }
}