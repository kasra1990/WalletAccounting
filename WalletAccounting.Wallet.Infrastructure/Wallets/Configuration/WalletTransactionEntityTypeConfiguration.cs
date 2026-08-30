using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Configuration;

internal sealed class WalletTransactionEntityTypeConfiguration:IEntityTypeConfiguration<WalletTransactionEntity>
{
    public void Configure(EntityTypeBuilder<WalletTransactionEntity> builder)
    {
        builder.ToTable("WalletTransactions", schema: "wallet");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.WalletId)
            .IsRequired();

        builder.Property(t => t.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.Amount)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(t => t.BalanceBefore)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(t => t.BalanceAfter)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(t => t.Reference)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(t => t.OccurredOnUtc)
            .IsRequired();

        builder.HasIndex(t => t.WalletId);
        builder.HasIndex(t => t.Reference);
    }
}