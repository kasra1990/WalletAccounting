namespace SharedKernel.Application.Abstractions.Identity;

/// <summary>Separates identifier creation from consumers so the identifier strategy can be replaced or tested.</summary>
/// <typeparam name="TId">The identifier type produced by this generator.</typeparam>
public interface IIdGenerator<out TId>
{
    /// <summary>Creates a new identifier for an entity or value that needs a unique identity.</summary>
    TId NewId();
}
