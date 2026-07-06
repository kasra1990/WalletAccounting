namespace SharedKernel.Domain.Rules.Domain;

public interface ITransitionRule<in T> : IRule
{
    bool CanTransition(T entity);
}
