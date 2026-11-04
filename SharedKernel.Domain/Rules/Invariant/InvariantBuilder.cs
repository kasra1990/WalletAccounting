using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.Rules.Invariant;

/// <summary>Collects checks for an entity and its nested objects, then reports whether all invariants hold.</summary>
/// <typeparam name="TEntity">The entity type whose invariants are being checked.</typeparam>
public sealed class InvariantBuilder<TEntity> where TEntity : IEntity
{

    // The root object against which the explicitly included rules are evaluated.
    private readonly TEntity _target;

    // Stores checks for the root entity until EnsureValid is called.
    private readonly List<ICheckRule<TEntity>> _rules = [];

    // Stores failed checks from nested objects, which validate themselves when included.
    private readonly List<Result> _nestedResults = [];

    /// <summary>Creates a builder bound to the entity whose invariants must hold.</summary>
    /// <param name="target">The root entity checked by the added rules.</param>
    public InvariantBuilder(TEntity target) => _target = target;

    /// <summary>Adds a rule for the root entity; null is ignored to simplify optional rule composition.</summary>
    /// <param name="rule">The check to run, or null when no check applies.</param>
    /// <returns>This builder so additional checks can be chained.</returns>
    public InvariantBuilder<TEntity> Include(ICheckRule<TEntity>? rule)
    {
        if (rule != null)  _rules.Add(rule);
        return this;
    }
    
    /// <summary>Validates nested objects immediately and retains their failures for the final result.</summary>
    /// <param name="nested">Objects that can validate their own invariants.</param>
    /// <returns>This builder so more checks can be chained.</returns>
    public InvariantBuilder<TEntity> IncludeNested(params IHasInvariants[] nested)
    {
        if (nested == null)
            return this;

        nested
            .ToList()
            .ForEach(item =>
            {
                // Delegate nested validation to each object's own invariant implementation.
                var result = item.EnsureInvariants();
                if (result.IsFailure)
                    _nestedResults.Add(result);
            });

        return this;
    }


    /// <summary>Evaluates root rules and then returns the first stored nested failure, if any.</summary>
    public Result EnsureValid()
    {
        // Evaluate root rules in declaration order and stop at the first violation.
        var broken = _rules.FirstOrDefault(r => r.IsBroken(_target));
        if (broken != null)
            return Result.Failure(broken.Error);

        if (_nestedResults.Any())
        {
            // Return the first nested failure so the caller receives a deterministic error.
            var nestedFail = _nestedResults.First(r => r.IsFailure);
            if (nestedFail.IsFailure)
                return nestedFail;
        }

        return Result.Success();
    }
}
