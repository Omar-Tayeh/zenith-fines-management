using System.ComponentModel.DataAnnotations;
using Fines.Core.Enums;

namespace Fines.Core.Filters;

public class FinesFilter
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public FineType? FineType { get; set; }
    public string? VehicleRegNo { get; set; }

    [Range(1, 100000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
