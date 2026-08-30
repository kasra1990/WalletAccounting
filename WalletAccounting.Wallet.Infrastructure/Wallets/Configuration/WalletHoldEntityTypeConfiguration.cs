using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Configuration;

internal sealed class WalletHoldEntityTypeConfiguration:IEntityTypeConfiguration<WalletHoldEntity>
{
    public void Configure(EntityTypeBuilder<WalletHoldEntity> builder)
    {

        builder.ToTable("WalletHolds", schema: "wallet");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.WalletId)
            .IsRequired();

        builder.Property(h => h.Amount)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(h => h.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(h => h.Reference)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(h => h.PlacedOnUtc)
            .IsRequired();

        builder.Property(h => h.ExpiresOnUtc)
            .IsRequired(false);

        builder.HasIndex(h => h.WalletId);
    }
}