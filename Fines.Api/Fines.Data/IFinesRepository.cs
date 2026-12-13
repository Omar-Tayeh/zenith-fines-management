using Fines.Core.Filters;
using Fines.Data.Models;

public interface IFinesRepository
{
    Task<FinesResult> GetFinesAsync(FinesFilter filter);
}