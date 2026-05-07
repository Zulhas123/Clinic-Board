namespace ClinicBoard.Application.Abstractions;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(DateOnly? from, DateOnly? to, CancellationToken cancellationToken = default);
}

public sealed record DashboardSummary(
    decimal TotalRevenue,
    int TotalCtCount,
    int TotalMriCount
);

