using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.Rules.Domain;

public readonly struct DomainRuleChain
{
    public static Result<RuleChainContext<T>> For<T>(T entity)
        where T : IEntity => Result.Success(new RuleChainContext<T>(entity));
}