using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WalletAccounting.Accounting.Infrastructure.Accounts;

namespace WalletAccounting.Accounting.Infrastructure;

public static class AccountingInfrastructureExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddAccountingInfrastructureServices(IConfiguration configuration)
        {
            
            // Register WalletWriteDbContext
            services.AddDbContext<AccountingWriteDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("WalletAccountingDb")));
            
            return services;
        }
    }
}