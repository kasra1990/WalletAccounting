using SharedKernel.Domain.Exceptions;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.ValueObjects.Errors;
using SharedKernel.Domain.ValueObjects.Rules;

namespace SharedKernel.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public CurrencyCode CurrencyCode { get; }

    public bool IsPositive => Amount > 0;
    public bool IsZero => Amount == 0;

    public static Money Zero(CurrencyCode currencyCode) => new(0,currencyCode);

    private Money(decimal amount, CurrencyCode currencyCode)
    {
        Amount = amount;
        CurrencyCode = currencyCode;
    }

    public static Result<Money> Create(decimal amount, CurrencyCode currencyCode) =>
        ValueObjectFactory.Create(amount, MoneyRules.Validate, p => new Money(amount, currencyCode));

    public Money Add(Money money)
    {
        EnsureSameCurrency(money);
        return new Money(Amount + money.Amount, CurrencyCode);
    }

    public Money Subtract(Money money)
    {
        EnsureSameCurrency(money);
        return new Money(Amount - money.Amount, CurrencyCode);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (!CurrencyCode.Equals(other.CurrencyCode))
            throw new DomainException(MoneyError.CurrencyMismatch);
    }
    
    public static Money operator +(Money left, Money right) => left.Add(right);

    public static Money operator -(Money left, Money right) => left.Subtract(right);
}