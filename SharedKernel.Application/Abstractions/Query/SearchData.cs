namespace SharedKernel.Application.Abstractions.Query;

/// <summary>Packages search text, ordering, and pagination settings for a read request.</summary>
/// <param name="SearchText">The text the query implementation should search for.</param>
/// <param name="Sort">The requested ordering expression.</param>
/// <param name="PageSize">The number of records requested on each page.</param>
/// <param name="PageIndex">The requested page index, with its base defined by the query implementation.</param>
public sealed record SearchData(string? SearchText, string? Sort, int PageSize, int PageIndex);
