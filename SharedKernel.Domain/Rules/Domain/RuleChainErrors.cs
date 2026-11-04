using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Stores reusable errors that explain invalid rule-chain phase ordering.</summary>
public static class RuleChainErrors
{
    /// <summary>Returned when transition checks are attempted after another phase has started.</summary>
    public static readonly Error TransitionMustBeFirst = Error.Problem(
        "RuleChain.Phase.TransitionMustBeFirst",
        "Transition must be the first phase."
    );

    /// <summary>Returned when business checks run after a phase other than transition or the initial phase.</summary>
    public static readonly Error BusinessOrderInvalid = Error.Problem(
        "RuleChain.Phase.BusinessOrderInvalid",
        "Business must run after Transition or as first phase."
    );
    /// <summary>Returned when the validation gate runs before any rule phase.</summary>
    public static readonly Error MissingRulePhase = Error.Problem(
        "RuleChain.Phase.MissingRulePhase",
        "At least one rule phase must be executed before EnsureValid()."
    );
    /// <summary>Returned when a state-changing action runs before the validation gate passes.</summary>
    public static readonly Error ApplyBeforeEnsureValid = Error.Problem(
        "RuleChain.Phase.ApplyBeforeEnsureValid",
        "EnsureValid() must be called before Apply()."
    );
}
