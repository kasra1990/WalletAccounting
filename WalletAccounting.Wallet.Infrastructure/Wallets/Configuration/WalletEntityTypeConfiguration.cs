using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Configuration;

internal class WalletEntityTypeConfiguration:IEntityTypeConfiguration<WalletAggregate>
{
    public void Configure(EntityTypeBuilder<WalletAggregate> builder)
    {
        builder.ToTable("Wallets", schema: "Wallet");
        
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.UserId).IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        
        // Optimistic Concurrency
        builder.Property(p=>p.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.OwnsOne(p => p.AvailableBalance, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("AvailableAmount")
                .HasPrecision(18, 4)
                .IsRequired();
            
            money.OwnsOne(m => m.CurrencyCode, currencyCode =>
            {
                currencyCode.Property(c => c.Value)
                    .HasColumnName("CurrencyCode")
                    .HasMaxLength(3)
                    .IsRequired();
            });
        });
        
        
        builder.OwnsOne(w => w.HeldBalance, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("HeldAmount")
                .HasPrecision(18, 4)
                .IsRequired();
            
            money.Ignore(m => m.CurrencyCode);
        });
        
        
        builder.HasMany(w => w.Transactions)
            .WithOne()
            .HasForeignKey(t => t.WalletId)
            .OnDelete(DeleteBehavior.Cascade);
        
        
        builder.HasIndex(w => new { w.UserId, CurrencyCode = "CurrencyCode" }).IsUnique();
        

    }
}