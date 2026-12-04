using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Accounts.Entities;
using WalletAccounting.Accounting.Domain.Accounts.ValueObjects;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Infrastructure.Accounts.Configuration;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<AccountAggregate>
{
    public void Configure(EntityTypeBuilder<AccountAggregate> builder)
    {
        builder.ToTable("Accounts");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasConversion(id => id.Value, p => AccountId.Create(p).Value)
            .ValueGeneratedNever();

        builder.Property(p => p.Code)
            .HasConversion(code => code.Value, p => AccountCode.Create(p).Value)
            .HasMaxLength(30);

        builder.Property(p => p.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.Currency)
            .HasConversion(currency => currency.Value, p => CurrencyCode.FromCode(p).Value)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .IsRequired();
        
        // Optimistic Concurrency
        builder.Property(p => p.Version)
            .IsConcurrencyToken();
        
        builder.Ignore(w => w.DomainEvents);
    }
}