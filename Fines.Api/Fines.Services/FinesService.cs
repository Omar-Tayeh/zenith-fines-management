using Fines.Core.Dtos;
using Fines.Core.Filters;
using Fines.Data.Models;

namespace Fines.Services;

public class FinesService : IFinesService
{
    private readonly IFinesRepository _finesRepository;

    public FinesService(IFinesRepository finesRepository)
    {
        _finesRepository = finesRepository;
    }

    public async Task<PagedFinesResponse> GetFinesAsync(FinesFilter filter)
    {
        var result = await _finesRepository.GetFinesAsync(filter);

        return new PagedFinesResponse
        {
            Items = result.Fines.Select(MapToResponse),
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = result.TotalCount
        };
    }

    private static FinesResponse MapToResponse(FinesEntity fine)
    {
        return new FinesResponse
        {
            Id = fine.Id,
            FineNo = fine.FineNo,
            FineDate = fine.FineDate,
            FineType = fine.FineType,
            VehicleRegNo = fine.Vehicle.RegistrationNumber,
            VehicleDriverName = fine.VehicleDriverName,
            CustomerName = fine.Customer.CompanyName
        };
    }
}
