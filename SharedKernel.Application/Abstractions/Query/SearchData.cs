namespace SharedKernel.Application.Abstractions.Query;

public sealed record SearchData(string? SearchText, string? Sort, int PageSize, int PageIndex);
