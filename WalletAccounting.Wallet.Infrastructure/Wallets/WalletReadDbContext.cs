using Microsoft.EntityFrameworkCore;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Infrastructure.Wallets;

internal sealed class WalletReadDbContext(DbContextOptions<WalletReadDbContext> options) : DbContext(options)
{
    public DbSet<WalletAggregate> Wallets => Set<WalletAggregate>();
    public DbSet<WalletTransactionEntity> WalletTransactions => Set<WalletTransactionEntity>();
    public DbSet<WalletHoldEntity> WalletHolds => Set<WalletHoldEntity>();
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
   modelBuilder.ApplyConfigurationsFromAssembly(AssemblyReference.Assembly);
        base.OnModelCreating(modelBuilder);
    }
}