namespace ClinicBoard.Application.Abstractions;

public interface ICsvImportService
{
    Task<CsvImportResult> ImportRevenueAsync(Stream csvStream, string originalFileName, CancellationToken cancellationToken = default);
    Task<CsvImportResult> ImportUtilizationAsync(Stream csvStream, string originalFileName, CancellationToken cancellationToken = default);
}

public sealed record CsvImportResult(int RowsRead, int RowsInserted, IReadOnlyList<string> Errors);
