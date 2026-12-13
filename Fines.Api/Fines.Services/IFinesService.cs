using Fines.Core.Dtos;
using Fines.Core.Filters;

public interface IFinesService
{
    Task<PagedFinesResponse> GetFinesAsync(FinesFilter filter);
}
