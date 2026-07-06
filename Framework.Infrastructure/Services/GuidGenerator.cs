using SharedKernel.Application.Abstractions.Identity;

namespace Framework.Infrastructure.Services;

public class GuidGenerator : IIdGenerator<Guid>
{
    public Guid NewId() => Guid.CreateVersion7();
}
