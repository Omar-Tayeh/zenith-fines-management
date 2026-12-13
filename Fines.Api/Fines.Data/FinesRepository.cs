using Fines.Core.Filters;
using Fines.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Fines.Data;

public class FinesRepository : IFinesRepository
{
    private readonly FinesDbContext _context;

    public FinesRepository(FinesDbContext context)
    {
        _context = context;
    }

    public async Task<FinesResult> GetFinesAsync(FinesFilter filter)
    {
        IQueryable<FinesEntity> query = _context.Fines
            .AsNoTracking()
            .Include(f => f.Vehicle)
            .Include(f => f.Customer);

        if (filter.FineType.HasValue)
        {
            query = query.Where(f => f.FineType == filter.FineType.Value);
        }

        if (filter.FromDate.HasValue)
        {
            var from = filter.FromDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(f => f.FineDate >= from);
        }

        if (filter.ToDate.HasValue)
        {
            var to = filter.ToDate.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(f => f.FineDate <= to);
        }

        if (!string.IsNullOrWhiteSpace(filter.VehicleRegNo))
        {
            // Match part of the registration, ignoring cases and spaces
            var reg = filter.VehicleRegNo.Replace(" ", "").ToUpper();
            query = query.Where(f => f.Vehicle.RegistrationNumber.Replace(" ", "").ToUpper().Contains(reg));
        }

        // Get the total before paging
        var totalCount = await query.CountAsync();

        var fines = await query
            .OrderByDescending(f => f.FineDate)
            .ThenBy(f => f.FineNo)
            .ThenBy(f => f.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new FinesResult
        {
            Fines = fines,
            TotalCount = totalCount
        };
    }
}
