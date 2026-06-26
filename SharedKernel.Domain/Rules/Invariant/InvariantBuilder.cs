using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.Rules.Invariant;

public sealed class InvariantBuilder<TEntity> where TEntity : IEntity
{

    private readonly TEntity _target;
    private readonly List<ICheckRule<TEntity>> _rules = [];
    private readonly List<Result> _nestedResults = [];

    public InvariantBuilder(TEntity target) => _target = target;

    public InvariantBuilder<TEntity> Include(ICheckRule<TEntity>? rule)
    {
        if (rule != null)  _rules.Add(rule);
        return this;
    }
    
    public InvariantBuilder<TEntity> IncludeNested(params IHasInvariants[] nested)
    {
        if (nested == null)
            return this;

        nested
            .ToList()
            .ForEach(item =>
            {
                var result = item.EnsureInvariants();
                if (result.IsFailure)
                    _nestedResults.Add(result);
            });

        return this;
    }


    public Result EnsureValid()
    {
        var broken = _rules.FirstOrDefault(r => r.IsBroken(_target));
        if (broken != null)
            return Result.Failure(broken.Error);

        if (_nestedResults.Any())
        {
            var nestedFail = _nestedResults.First(r => r.IsFailure);
            if (nestedFail.IsFailure)
                return nestedFail;
        }

        return Result.Success();
    }
}