using Fines.Core.Enums;
using Fines.Core.Filters;
using Fines.Data;
using Fines.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Fines.Tests
{
    // Uses the in-memory database with the seeded fines
    public class FinesRepositoryTests
    {
        private readonly FinesDbContext _context;
        private readonly FinesRepository _repository;

        public FinesRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<FinesDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new FinesDbContext(options);
            _context.Database.EnsureCreated();
            _repository = new FinesRepository(_context);
        }

        [Fact]
        public async Task GetFinesAsync_WithNoFilters_ReturnsFirstPageNewestFirst()
        {
            var result = await _repository.GetFinesAsync(new FinesFilter());

            Assert.Equal(25, result.TotalCount);
            Assert.Equal(10, result.Fines.Count());
            Assert.Equal("F006", result.Fines.First().FineNo);
        }

        [Fact]
        public async Task GetFinesAsync_WithFineType_ReturnsOnlyThatType()
        {
            var result = await _repository.GetFinesAsync(new FinesFilter { FineType = FineType.Parking });

            Assert.Equal(5, result.TotalCount);
            Assert.All(result.Fines, f => Assert.Equal(FineType.Parking, f.FineType));
        }

        [Fact]
        public async Task GetFinesAsync_WithDateRange_IncludesTheWholeLastDay()
        {
            _context.Fines.Add(new FinesEntity { Id = 100, FineNo = "LATE", FineDate = new DateTime(2026, 12, 8, 15, 30, 0), VehicleId = 1, CustomerId = 1 });
            await _context.SaveChangesAsync();
            var day = new DateOnly(2026, 12, 8);

            var result = await _repository.GetFinesAsync(new FinesFilter { FromDate = day, ToDate = day });

            Assert.Equal(new[] { "LATE", "F001" }, result.Fines.Select(f => f.FineNo));
        }

        [Fact]
        public async Task GetFinesAsync_WithPartOfRegistration_IgnoresCaseAndSpaces()
        {
            var result = await _repository.GetFinesAsync(new FinesFilter { VehicleRegNo = "ab c" });

            var fine = Assert.Single(result.Fines);
            Assert.Equal("F001", fine.FineNo);
        }

        [Fact]
        public async Task GetFinesAsync_WithSeveralFilters_AppliesAllOfThem()
        {
            var filter = new FinesFilter
            {
                FineType = FineType.Speeding,
                FromDate = new DateOnly(2026, 12, 1),
                ToDate = new DateOnly(2026, 12, 9)
            };

            var result = await _repository.GetFinesAsync(filter);

            Assert.Equal(new[] { "F001", "F005" }, result.Fines.Select(f => f.FineNo));
        }

        [Fact]
        public async Task GetFinesAsync_AcrossAllPages_ReturnsEveryFineOnce()
        {
            var fineNumbers = new List<string>();

            for (var page = 1; page <= 3; page++)
            {
                var result = await _repository.GetFinesAsync(new FinesFilter { Page = page });
                fineNumbers.AddRange(result.Fines.Select(f => f.FineNo));
            }

            Assert.Equal(25, fineNumbers.Count);
            Assert.Equal(25, fineNumbers.Distinct().Count());
        }
    }
}
