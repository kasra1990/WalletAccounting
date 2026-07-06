using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Invariant;

namespace SharedKernel.Domain.Rules.Domain;

public static class RuleChainExtensions
{
    public static Result<RuleChainContext<T>> Transition<T>(
        this Result<RuleChainContext<T>> result,
        params ITransitionRule<T>[] rules
    )
        where T : IEntity
    {
        if (result.IsFailure)
            return result;

        var ctx = result.Value;

        if (rules == null || rules.Length == 0)
            return Result<RuleChainContext<T>>.Success(ctx);

        if (ctx.Phase != RuleChainPhase.None)
            return Result<RuleChainContext<T>>.Failure(RuleChainErrors.TransitionMustBeFirst);

        var canNotTransformedRule = rules.FirstOrDefault(rule => !rule.CanTransition(ctx.Entity));
        if (canNotTransformedRule is not null)
            return Result<RuleChainContext<T>>.Failure(canNotTransformedRule.Error);

        ctx.MarkTransitionChecked();
        return Result<RuleChainContext<T>>.Success(ctx);
    }

    public static Result<RuleChainContext<T>> Business<T>(
        this Result<RuleChainContext<T>> result,
        params ICheckRule<T>[] rules
    )
        where T : IEntity
    {
        if (result.IsFailure)
            return result;

        var ctx = result.Value;

        if (ctx.Phase != RuleChainPhase.None && ctx.Phase != RuleChainPhase.TransitionChecked)
            return Result<RuleChainContext<T>>.Failure(RuleChainErrors.BusinessOrderInvalid);

        var brokenRule = rules.FirstOrDefault(rule => rule.IsBroken(ctx.Entity));
        if (brokenRule is not null)
            return Result<RuleChainContext<T>>.Failure(brokenRule.Error);

        ctx.MarkBusinessChecked();
        return Result<RuleChainContext<T>>.Success(ctx);
    }

    public static Result<RuleChainContext<T>> EnsureValid<T>(
        this Result<RuleChainContext<T>> result
    )
        where T : IEntity
    {
        if (result.IsFailure)
            return result;

        var ctx = result.Value;

        if (
            ctx.Phase != RuleChainPhase.TransitionChecked
            && ctx.Phase != RuleChainPhase.BusinessChecked
        )
            return Result<RuleChainContext<T>>.Failure(RuleChainErrors.MissingRulePhase);

        ctx.MarkValidationChecked();
        return Result<RuleChainContext<T>>.Success(ctx);
    }

    public static Result<T> Apply<T>(
        this Result<RuleChainContext<T>> result,
        Action<T> commitAction
    )
        where T : IEntity
    {
        if (result.IsFailure)
            return Result<T>.Failure(result.Error);

        var ctx = result.Value;

        if (ctx.Phase != RuleChainPhase.ValidationChecked)
            return Result<T>.Failure(RuleChainErrors.ApplyBeforeEnsureValid);

        commitAction(ctx.Entity);
        ctx.MarkCompleteChecked();

        return Result<T>.Success(ctx.Entity);
    }
}
