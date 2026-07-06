using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Rules.Domain;

public static class RuleChainErrors
{
    public static readonly Error TransitionMustBeFirst = Error.Problem(
        "RuleChain.Phase.TransitionMustBeFirst",
        "Transition must be the first phase."
    );

    public static readonly Error BusinessOrderInvalid = Error.Problem(
        "RuleChain.Phase.BusinessOrderInvalid",
        "Business must run after Transition or as first phase."
    );
    public static readonly Error MissingRulePhase = Error.Problem(
        "RuleChain.Phase.MissingRulePhase",
        "At least one rule phase must be executed before EnsureValid()."
    );
    public static readonly Error ApplyBeforeEnsureValid = Error.Problem(
        "RuleChain.Phase.ApplyBeforeEnsureValid",
        "EnsureValid() must be called before Apply()."
    );
}
