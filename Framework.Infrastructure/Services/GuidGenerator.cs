using SharedKernel.Application.Abstractions.Identity;

namespace Framework.Infrastructure.Services;

/// <summary>Provides time-ordered Guid version 7 identifiers behind the shared generator contract.</summary>
public class GuidGenerator : IIdGenerator<Guid>
{
    /// <summary>Creates a new Guid version 7 so identifiers have useful temporal ordering in storage.</summary>
    public Guid NewId() => Guid.CreateVersion7();
}
