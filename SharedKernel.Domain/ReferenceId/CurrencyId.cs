namespace SharedKernel.Domain.ReferenceId;

/// <summary>Wraps a currency reference identifier so it is distinct from unrelated Guid values.</summary>
/// <param name="Value">The Guid that identifies the referenced currency.</param>
public record CurrencyId(Guid Value);
