namespace SharedKernel.Application.Abstractions.Query;

public record PagedParam
{
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}