using System.ComponentModel.DataAnnotations;
using Packly.Models.Enum;

namespace Packly.Models.DTOs.Library;

public record LibraryFilterDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }

    [EnumDataType(typeof(Status))]
    public Status? Status { get; set; }

    [EnumDataType(typeof(Platform))]
    public Platform? Platform { get; set; }

    [EnumDataType(typeof(SortBy))]
    public SortBy SortBy { get; set; } = SortBy.Name;

    public bool OnlyDeleted { get; set; } = false;
}
