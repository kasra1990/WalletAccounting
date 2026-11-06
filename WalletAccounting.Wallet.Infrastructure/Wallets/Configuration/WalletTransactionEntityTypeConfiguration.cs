using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Entities;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Configuration;

internal sealed class WalletTransactionEntityTypeConfiguration:IEntityTypeConfiguration<WalletTransactionEntity>
{
    public void Configure(EntityTypeBuilder<WalletTransactionEntity> builder)
    {
        builder.ToTable("WalletTransactions", "wallet");
        
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        
        builder.Property(t => t.WalletId).IsRequired();

        builder.Property(t => t.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(t => t.OccurredOnUtc).IsRequired();

    
        builder.Property(t => t.Reference)
            .HasConversion(
                r => r.Value,
                v => TransactionReference.Create(v).Value)
            .HasColumnName("Reference")
            .HasMaxLength(100)
            .IsRequired();

       
        builder.OwnsOne(h => h.Amount, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Amount)
                .HasColumnName("Amount")
                .HasColumnType("decimal(18,4)")
                .IsRequired();

            moneyBuilder.Property(m => m.CurrencyCode)
                .HasConversion(
                    currency => currency.Value,
                    value => CurrencyCode.FromCode(value).Value)
                .HasColumnName("CurrencyCode")
                .HasMaxLength(3)
                .IsFixedLength()
                .IsRequired();
        });

       
        builder.OwnsOne(t => t.BalanceBefore, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Amount)
                .HasColumnName("BalanceBefore")
                .HasColumnType("decimal(18,4)")
                .IsRequired();
            
            moneyBuilder.Property(m => m.CurrencyCode)
                .HasConversion(
                    currency => currency.Value,
                    value => CurrencyCode.FromCode(value).Value)
                .HasColumnName("CurrencyCode")
                .HasMaxLength(3)
                .IsFixedLength()
                .IsRequired();
        });

      
        builder.OwnsOne(t => t.BalanceAfter, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Amount)
                .HasColumnName("BalanceAfter")
                .HasColumnType("decimal(18,4)")
                .IsRequired();
            
            moneyBuilder.Property(m => m.CurrencyCode)
                .HasConversion(
                    currency => currency.Value,
                    value => CurrencyCode.FromCode(value).Value)
                .HasColumnName("CurrencyCode")
                .HasMaxLength(3)
                .IsFixedLength()
                .IsRequired();
        });

 
        builder.HasIndex(t => new { t.WalletId, t.OccurredOnUtc })
            .HasDatabaseName("IX_WalletTransactions_WalletId_OccurredOnUtc");

        builder.HasIndex(t => t.Reference)
            .HasDatabaseName("IX_WalletTransactions_Reference");

        builder.HasIndex(t => t.Status)
            .HasDatabaseName("IX_WalletTransactions_Status");
    }
}