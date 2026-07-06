namespace SharedKernel.Domain.Abstractions;

public interface IAuditable
{
    string? CreatedBy { get; }
    DateTime CreatedOnUtc { get; }
    string? ModifiedBy { get; }
    DateTime? ModifiedOnUtc { get; }
}
