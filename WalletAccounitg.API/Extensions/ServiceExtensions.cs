
using WalletAccounting.Accounting.Infrastructure;
using WalletAccounting.Wallet.Infrastructure;
using WalletAccounting.Wallet.Presentation;

namespace WalletAccounting.API.Extensions;

public static class ServiceExtensions
{
    extension (IServiceCollection services)
    {
        public IServiceCollection AddServices(IConfiguration configuration)
        {
            return services
                .AddWalletPresentationServices()
                .AddWalletInfrastructureServices(configuration)
                .AddAccountingInfrastructureServices(configuration)
                .AddOpenApi();
        }
    }
    

}