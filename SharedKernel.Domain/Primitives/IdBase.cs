namespace SharedKernel.Domain.Primitives;


public abstract record IdBase<T>(T Value)
{
    public override string ToString() => Value?.ToString() ?? string.Empty;
}
