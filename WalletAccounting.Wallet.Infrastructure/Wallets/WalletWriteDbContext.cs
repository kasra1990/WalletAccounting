using Microsoft.EntityFrameworkCore;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Infrastructure.Wallets;

internal sealed class WalletWriteDbContext(DbContextOptions<WalletWriteDbContext> options) : DbContext(options)
{
    public DbSet<WalletAggregate> Wallets => Set<WalletAggregate>();
    public DbSet<WalletTransactionEntity> WalletTransactions => Set<WalletTransactionEntity>();
    public DbSet<WalletHoldEntity> WalletHolds => Set<WalletHoldEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Wallet");
        modelBuilder.ApplyConfigurationsFromAssembly(AssemblyReference.Assembly);
        base.OnModelCreating(modelBuilder);
    }
}