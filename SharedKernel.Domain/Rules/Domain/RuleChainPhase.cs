namespace SharedKernel.Domain.Rules.Domain;

public enum RuleChainPhase
{
    None = 0,
    TransitionChecked = 1,
    BusinessChecked = 2,
    ValidationChecked = 3,
    CompleteChecked = 4,
}
