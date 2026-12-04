using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Accounts.Entities;
using WalletAccounting.Accounting.Domain.JournalEntries.Entities;
using WalletAccounting.Accounting.Domain.JournalEntries.ValueObjects;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Infrastructure.Accounts.Configuration;

internal sealed class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntryAggregate>
{
    public void Configure(EntityTypeBuilder<JournalEntryAggregate> builder)
    {
        builder.ToTable("JournalEntries");

        builder.HasKey(x => x.Id);

        builder.Property(p => p.Id)
            .HasConversion(id => id.Value, p => JournalEntryId.Create(p).Value)
            .ValueGeneratedNever();

        builder.Property(p => p.ReferenceNumber)
            .HasMaxLength(100)
            .IsRequired();
        
        builder.HasIndex(x => x.ReferenceNumber);


        builder.Property(p => p.Currency)
            .HasConversion(currency => currency.Value, p => CurrencyCode.FromCode(p).Value)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.PostedOnUtc)
            .IsRequired();

        builder.Property(x => x.IsPosted)
            .IsRequired();

        builder.Property(x => x.Version)
            .IsConcurrencyToken();


        builder.OwnsMany(p => p.Lines, lineBuilder =>
        {
            lineBuilder.ToTable("JournalEntryLines");

            lineBuilder.WithOwner().HasForeignKey("JournalEntryId");
            
            lineBuilder.Property<Guid>("Id");
            
            lineBuilder.HasKey("Id");
            
            lineBuilder.Property(l => l.AccountId)
                .HasConversion(id => id.Value, p => AccountId.Create(p).Value)
                .IsRequired();

            // ارتباط با جدول Accounts (رابطه کلید خارجی)
            lineBuilder.HasOne<AccountAggregate>()
                .WithMany()
                .HasForeignKey(l => l.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // نگاشت Value Object متعلق به پول (Money)
            lineBuilder.OwnsOne(l => l.Amount, moneyBuilder =>
            {
                moneyBuilder.Property(m => m.Amount)
                    .HasColumnName("Amount")
                    .HasPrecision(18, 4)
                    .IsRequired();

                moneyBuilder.Property(m => m.CurrencyCode)
                    .HasColumnName("CurrencyCode")
                    .HasConversion(currency => currency.Value, p => CurrencyCode.FromCode(p).Value)
                    .HasMaxLength(3)
                    .IsRequired();
            });
            
            lineBuilder.Property(l => l.Direction)
                .HasConversion<int>()
                .IsRequired();

            lineBuilder.Property(l => l.Description)
                .HasMaxLength(250);
        });
        
        // دسترسی به فیلد خصوصی _lines از طریق EF Core Property Access
        builder.Metadata
            .FindNavigation(nameof(JournalEntryAggregate.Lines))?
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}