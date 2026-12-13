namespace Fines.Core.Dtos;

public class PagedFinesResponse
{
    public IEnumerable<FinesResponse> Items { get; set; } = new List<FinesResponse>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
}
