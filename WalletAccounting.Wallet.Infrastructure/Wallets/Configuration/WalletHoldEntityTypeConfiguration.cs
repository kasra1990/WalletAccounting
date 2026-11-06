using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Entities;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Configuration;

internal sealed class WalletHoldEntityTypeConfiguration:IEntityTypeConfiguration<WalletHoldEntity>
{
    public void Configure(EntityTypeBuilder<WalletHoldEntity> builder)
    {

        builder.ToTable("WalletHolds", schema: "wallet");

        builder.HasKey(h => h.Id);
        
        builder.Property(h => h.Id).ValueGeneratedNever();

        builder.Property(h => h.WalletId).IsRequired();

        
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

       
        builder.Property(h => h.Reference)
            .HasConversion(
                r => r.Value,
                v => TransactionReference.Create(v).Value)
            .HasColumnName("Reference")
            .HasMaxLength(100)
            .IsRequired();

    
        builder.Property(h => h.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

   
        builder.Property(h => h.PlacedOnUtc)
            .IsRequired();

        builder.Property(h => h.ReleasedOnUtc)
            .IsRequired(false);

        builder.Property(h => h.CapturedOnUtc)
            .IsRequired(false);

        builder.Property(h => h.ExpiresOnUtc)
            .IsRequired(false);

      
        builder.HasIndex(h => new { h.WalletId, h.Status })
            .HasDatabaseName("IX_WalletHolds_WalletId_Status");

    
        builder.HasIndex(h => new { h.Status, h.ExpiresOnUtc })
            .HasDatabaseName("IX_WalletHolds_Status_ExpiresOnUtc");

     
        builder.HasIndex(h => h.Reference)
            .HasDatabaseName("IX_WalletHold_Reference"); 

       
        builder.HasIndex(h => new { h.Status, h.ReleasedOnUtc, h.CapturedOnUtc })
            .HasDatabaseName("IX_WalletHolds_Status_Released_Captured");
    }
}