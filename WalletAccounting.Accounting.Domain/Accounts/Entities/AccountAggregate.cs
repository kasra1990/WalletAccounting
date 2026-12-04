using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Accounts.Events;
using WalletAccounting.Accounting.Domain.Accounts.Rules.Business;
using WalletAccounting.Accounting.Domain.Accounts.ValueObjects;
using WalletAccounting.Accounting.Domain.Enums;
using WalletAccounting.Accounting.Domain.ValueObjects;

namespace WalletAccounting.Accounting.Domain.Accounts.Entities;

internal sealed class AccountAggregate : AggregateRoot<AccountId>
{
    public AccountCode Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public AccountType Type { get; private set; }
    public CurrencyCode Currency { get; private set; } = null!;
    public bool IsActive { get; private set; }

    // for Ef Core
    private AccountAggregate()
    {
    }

    public static AccountAggregate Create(
        AccountId accountId,
        AccountCode code,
        string name,
        AccountType type,
        CurrencyCode currency)
    {
        var account = new AccountAggregate();
        account.RaiseEvent(new AccountCreatedDomainEvent(
            accountId,
            code.Value,
            name,
            type,
            currency.Value,
            1
        ));

        return account;
    }

    public Result Deactivate() =>
        DomainRuleChain
            .For(this)
            .Business(new CanInActiveAccountRule())
            .EnsureValid()
            .Apply(p => RaiseEvent(new AccountDeactivatedDomainEvent(Id, Version + 1)));

    public Result Activate()=>
        DomainRuleChain
            .For(this)
            .Business(new CanActiveAccountRule())
            .EnsureValid()
            .Apply(p => RaiseEvent(new AccountDeactivatedDomainEvent(Id, Version + 1)));

    public override Result EnsureInvariants() =>
        InvariantChain
            .For(this)
            .EnsureValid();

    protected override void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case AccountCreatedDomainEvent e:
                var accountCode = AccountCode.Create(e.Code).Value;
                var currencyCode = CurrencyCode.FromCode(e.Currency).Value;
                Id = e.AccountId;
                Code = accountCode;
                Name = e.Name;
                Type = e.Type;
                Currency = currencyCode;
                IsActive = true;
                Version = e.AggregateVersion;
                break;

            case AccountDeactivatedDomainEvent e:
                IsActive = false;
                Version = e.AggregateVersion;
                break;

            case AccountActivatedDomainEvent e:
                IsActive = true;
                Version = e.AggregateVersion;
                break;
        }
    }
}