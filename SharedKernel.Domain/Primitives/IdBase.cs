namespace SharedKernel.Domain.Primitives;


/// <summary>Base record for strongly typed identifiers that wrap a primitive value.</summary>
/// <typeparam name="T">The type of the wrapped identifier value.</typeparam>
/// <param name="Value">The underlying value that uniquely identifies the domain concept.</param>
public abstract record IdBase<T>(T Value)
{
    /// <summary>Returns the wrapped value as text for logging and diagnostics.</summary>
    public override string ToString() => Value?.ToString() ?? string.Empty;
}
