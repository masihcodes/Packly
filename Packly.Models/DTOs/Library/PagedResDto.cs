namespace Packly.Models.DTOs.Library;

public record PagedResDto<T>
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
    public ICollection<T> Data { get; init; } = [];
}
