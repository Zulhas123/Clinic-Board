using ClinicBoard.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace ClinicBoard.Infrastructure.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly Persistence.ClinicBoardDbContext _dbContext;

    public DashboardService(Persistence.ClinicBoardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardSummary> GetSummaryAsync(DateOnly? from, DateOnly? to, CancellationToken cancellationToken = default)
    {
        var revenueQuery = _dbContext.RevenueRecords.AsNoTracking().AsQueryable();
        var utilQuery = _dbContext.UtilizationRecords.AsNoTracking().AsQueryable();

        if (from is not null)
        {
            revenueQuery = revenueQuery.Where(x => x.Date >= from.Value);
            utilQuery = utilQuery.Where(x => x.Date >= from.Value);
        }

        if (to is not null)
        {
            revenueQuery = revenueQuery.Where(x => x.Date <= to.Value);
            utilQuery = utilQuery.Where(x => x.Date <= to.Value);
        }

        var totalRevenue = await revenueQuery.SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m;
        var totalCtCount = await utilQuery.Where(x => x.EquipmentType == "CT").SumAsync(x => (int?)x.Count, cancellationToken) ?? 0;
        var totalMriCount = await utilQuery.Where(x => x.EquipmentType == "MRI").SumAsync(x => (int?)x.Count, cancellationToken) ?? 0;

        return new DashboardSummary(totalRevenue, totalCtCount, totalMriCount);
    }
}

