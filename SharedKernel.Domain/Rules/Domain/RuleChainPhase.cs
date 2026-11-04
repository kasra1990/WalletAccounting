namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Names the stages used to enforce a safe order for domain rule evaluation.</summary>
public enum RuleChainPhase
{
    /// <summary>No rule stage has completed.</summary>
    None = 0,
    /// <summary>State-transition rules have been checked.</summary>
    TransitionChecked = 1,
    /// <summary>Business rules have been checked.</summary>
    BusinessChecked = 2,
    /// <summary>The chain passed validation and can apply a change.</summary>
    ValidationChecked = 3,
    /// <summary>The final state-changing action has completed.</summary>
    CompleteChecked = 4,
}
