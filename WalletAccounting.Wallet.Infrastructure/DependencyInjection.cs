using Framework.Infrastructure.Abstraction;
using Framework.Infrastructure.Mediator;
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
        public IServiceCollection AddWalletInfrastructureServices(IConfiguration configuration)
        {
            services.AddMediator(Application.AssemblyReference.Assembly, false);
            
            // Register WalletWriteDbContext
            services.AddDbContext<WalletWriteDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("WalletAccountingDb")));

            // Register WalletReadDbContext
            services.AddDbContextPool<WalletReadDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("WalletAccountingDb");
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


            services.AddScoped<IUnitOfWork>(provider =>
            {
                var walletContext = provider.GetRequiredService<WalletWriteDbContext>();
                return new UnitOfWork(walletContext);
            });


            services
                .AddSingleton<IIdGenerator<Guid>, GuidGenerator>()
                .AddScoped<IWalletCommandRepository, WalletCommandRepository>()
                .AddScoped<IWalletQueryRepository, WalletQueryRepository>();

            return services;
        }
    }
}