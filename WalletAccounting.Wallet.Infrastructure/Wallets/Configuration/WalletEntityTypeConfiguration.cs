using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Entities;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Configuration;

internal class WalletEntityTypeConfiguration : IEntityTypeConfiguration<WalletAggregate>
{
    public void Configure(EntityTypeBuilder<WalletAggregate> builder)
    {
        builder.ToTable("Wallets", schema: "Wallet");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasConversion(id => id.Value, v => WalletId.Create(v).Value)
            .ValueGeneratedNever();

        builder.Property(p => p.UserId);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();


        builder.Property(w => w.ClosedOnUtc)
            .IsRequired(false);

        builder.Property(w => w.CreatedOnUtc)
            .IsRequired();

        builder.Property(w => w.ModifiedOnUtc)
            .IsRequired(false);
        
        builder.Property(w => w.Currency)
            .HasConversion(
                c => c.Value,
                val => CurrencyCode.FromCode(val).Value)
            .HasColumnName("Currency")
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.OwnsOne(w => w.AvailableBalance, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Amount)
                .HasColumnName("AvailableBalance")
                .HasColumnType("decimal(18,4)")
                .IsRequired();

            moneyBuilder.Property(m => m.CurrencyCode) 
                .HasConversion(
                    c => c.Value,
                    val => CurrencyCode.FromCode(val).Value)
                .HasColumnName("AvailableBalance_CurrencyCode")
                .HasMaxLength(3)
                .IsFixedLength()
                .IsRequired();
        });

        builder.OwnsOne(w => w.HeldBalance, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Amount)
                .HasColumnName("HeldBalance")
                .HasColumnType("decimal(18,4)")
                .IsRequired();

            moneyBuilder.Property(m => m.CurrencyCode)
                .HasConversion(
                    c => c.Value,
                    val => CurrencyCode.FromCode(val).Value)
                .HasColumnName("HeldBalance_CurrencyCode")
                .HasMaxLength(3)
                .IsFixedLength()
                .IsRequired();
        });

     
        builder.Property(p => p.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();


        builder.HasIndex(w => new { w.UserId, w.Currency })
            .IsUnique()
            .HasDatabaseName("IX_Wallets_UserId_Currency");


        builder.HasIndex(w => w.Status)
            .HasDatabaseName("IX_Wallets_Status");


        builder.HasMany(w => w.Transactions)
            .WithOne()
            .HasForeignKey(t => t.WalletId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(w => w.Holds)
            .WithOne()
            .HasForeignKey(h => h.WalletId)
            .OnDelete(DeleteBehavior.Restrict);
        
        
        builder.Ignore(w => w.DomainEvents);

        builder.Navigation(w => w.Transactions)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(w => w.Holds)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}