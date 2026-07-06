namespace SharedKernel.Application.Abstractions.Query;

public sealed record FilterData(string? Criteria, string? Sort, int? PageSize, int? PageIndex);
