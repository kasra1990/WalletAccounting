using Framework.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions.Identity;
using WalletAccounting.Wallet.Application.Contract.Wallets;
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
            // Register WalletWriteDbContext
            services.AddDbContext<WalletWriteDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            
            // Register WalletReadDbContext
            services.AddDbContextPool<WalletReadDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null);

                    sqlOptions.CommandTimeout(30);
                });
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                options.EnableThreadSafetyChecks(false);
            });

            
            services
                .AddSingleton<IIdGenerator<Guid>, GuidGenerator>()
                .AddScoped<IWalletCommandRepository, WalletCommandRepository>()
                .AddScoped<IWalletQueryRepository, WalletQueryRepository>();

            return services;
        }
    }
}