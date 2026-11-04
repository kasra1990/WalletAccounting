using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Invariant;

namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Implements staged transition checks, business checks, validation, and state changes.</summary>
public static class RuleChainExtensions
{
    /// <summary>Runs transition rules at the start of the chain and returns the first rejected transition.</summary>
    /// <typeparam name="T">The entity type checked by the transition rules.</typeparam>
    /// <param name="result">The current chain context, or an earlier failure to propagate.</param>
    /// <param name="rules">The transition rules to evaluate.</param>
    public static Result<RuleChainContext<T>> Transition<T>(
        this Result<RuleChainContext<T>> result,
        params ITransitionRule<T>[] rules
    )
        where T : IEntity
    {
        if (result.IsFailure)
            return result;

        // Keep the validated entity and phase together for the remaining chain stages.
        var ctx = result.Value;

        if (rules == null || rules.Length == 0)
            return Result<RuleChainContext<T>>.Success(ctx);

        if (ctx.Phase != RuleChainPhase.None)
            return Result<RuleChainContext<T>>.Failure(RuleChainErrors.TransitionMustBeFirst);

        // Find the first rule that refuses the entity's requested transition.
        var canNotTransformedRule = rules.FirstOrDefault(rule => !rule.CanTransition(ctx.Entity));
        if (canNotTransformedRule is not null)
            return Result<RuleChainContext<T>>.Failure(canNotTransformedRule.Error);

        ctx.MarkTransitionChecked();
        return Result<RuleChainContext<T>>.Success(ctx);
    }

    /// <summary>Runs business rules initially or after transition checks, then records the completed phase.</summary>
    /// <typeparam name="T">The entity type checked by the business rules.</typeparam>
    /// <param name="result">The current chain context, or an earlier failure to propagate.</param>
    /// <param name="rules">The business rules to evaluate.</param>
    public static Result<RuleChainContext<T>> Business<T>(
        this Result<RuleChainContext<T>> result,
        params ICheckRule<T>[] rules
    )
        where T : IEntity
    {
        if (result.IsFailure)
            return result;

        // Read the context only after confirming that an earlier stage succeeded.
        var ctx = result.Value;

        if (ctx.Phase != RuleChainPhase.None && ctx.Phase != RuleChainPhase.TransitionChecked)
            return Result<RuleChainContext<T>>.Failure(RuleChainErrors.BusinessOrderInvalid);

        // Stop at the first violated business rule so the caller receives one actionable error.
        var brokenRule = rules.FirstOrDefault(rule => rule.IsBroken(ctx.Entity));
        if (brokenRule is not null)
            return Result<RuleChainContext<T>>.Failure(brokenRule.Error);

        ctx.MarkBusinessChecked();
        return Result<RuleChainContext<T>>.Success(ctx);
    }

    /// <summary>Requires a transition or business phase to have run before allowing a state change.</summary>
    /// <typeparam name="T">The entity type carried by the rule context.</typeparam>
    /// <param name="result">The current chain context, or an earlier failure to propagate.</param>
    public static Result<RuleChainContext<T>> EnsureValid<T>(
        this Result<RuleChainContext<T>> result
    )
        where T : IEntity
    {
        if (result.IsFailure)
            return result;

        // The context identifies which rule phases have already completed.
        var ctx = result.Value;

        if (
            ctx.Phase != RuleChainPhase.TransitionChecked
            && ctx.Phase != RuleChainPhase.BusinessChecked
        )
            return Result<RuleChainContext<T>>.Failure(RuleChainErrors.MissingRulePhase);

        ctx.MarkValidationChecked();
        return Result<RuleChainContext<T>>.Success(ctx);
    }

    /// <summary>Runs the final state-changing action only after the validation gate succeeds.</summary>
    /// <typeparam name="T">The entity type changed by the action.</typeparam>
    /// <param name="result">The validated chain context, or an earlier failure to propagate.</param>
    /// <param name="commitAction">The action that applies the approved change to the entity.</param>
    public static Result<T> Apply<T>(
        this Result<RuleChainContext<T>> result,
        Action<T> commitAction
    )
        where T : IEntity
    {
        if (result.IsFailure)
            return Result<T>.Failure(result.Error);

        // Retain the validated entity so the supplied action and returned value refer to the same object.
        var ctx = result.Value;

        if (ctx.Phase != RuleChainPhase.ValidationChecked)
            return Result<T>.Failure(RuleChainErrors.ApplyBeforeEnsureValid);

        commitAction(ctx.Entity);
        ctx.MarkCompleteChecked();

        return Result<T>.Success(ctx.Entity);
    }
}
