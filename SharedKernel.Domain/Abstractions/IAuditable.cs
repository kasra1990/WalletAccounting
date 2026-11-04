namespace SharedKernel.Domain.Abstractions;

/// <summary>Identifies entities whose creation and modification metadata must be retained.</summary>
public interface IAuditable
{
    /// <summary>Gets the user or process that created the entity, when known.</summary>
    string? CreatedBy { get; }

    /// <summary>Gets the UTC time when the entity was created.</summary>
    DateTime CreatedOnUtc { get; }

    /// <summary>Gets the user or process that last modified the entity, when known.</summary>
    string? ModifiedBy { get; }

    /// <summary>Gets the UTC time of the last modification, or null when it has never been modified.</summary>
    DateTime? ModifiedOnUtc { get; }
}
