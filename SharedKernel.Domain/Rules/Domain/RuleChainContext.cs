using SharedKernel.Domain.Abstractions;

namespace SharedKernel.Domain.Rules.Domain;

public sealed class RuleChainContext<T>
    where T : IEntity
{
    public T Entity { get; }
    public RuleChainPhase Phase { get; private set; }

    public RuleChainContext(T entity)
    {
        Entity = entity;
        Phase = RuleChainPhase.None;
    }

    public void MarkTransitionChecked() => Phase = RuleChainPhase.TransitionChecked;

    public void MarkBusinessChecked() => Phase = RuleChainPhase.BusinessChecked;

    public void MarkValidationChecked() => Phase = RuleChainPhase.ValidationChecked;

    public void MarkCompleteChecked() => Phase = RuleChainPhase.CompleteChecked;
}
