namespace SharedKernel.Application.Abstractions.Query;

/// <summary>Packages optional criteria, ordering, and page settings for a filtered read request.</summary>
/// <param name="Criteria">The filter expression or criteria understood by the query implementation.</param>
/// <param name="Sort">The requested ordering, when supplied.</param>
/// <param name="PageSize">The requested page length, or null when the implementation should choose a default.</param>
/// <param name="PageIndex">The requested zero- or one-based page index, as defined by the implementation.</param>
public sealed record FilterData(string? Criteria, string? Sort, int? PageSize, int? PageIndex);
