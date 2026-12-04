using Microsoft.EntityFrameworkCore;
using WalletAccounting.Accounting.Domain.Accounts.Entities;
using WalletAccounting.Accounting.Domain.JournalEntries.Entities;

namespace WalletAccounting.Accounting.Infrastructure.Accounts;

internal sealed class AccountingWriteDbContext(DbContextOptions<AccountingWriteDbContext> options) : DbContext(options)
{
    public DbSet<AccountAggregate> Accounts => Set<AccountAggregate>();
    public DbSet<JournalEntryAggregate> JournalEntries => Set<JournalEntryAggregate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("accounting");
        modelBuilder.ApplyConfigurationsFromAssembly(AssemblyReference.Assembly);
        base.OnModelCreating(modelBuilder);
    }
}