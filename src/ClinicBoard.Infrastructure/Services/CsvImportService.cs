using System.Globalization;
using ClinicBoard.Application.Abstractions;
using ClinicBoard.Domain.Entities;
using ClinicBoard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicBoard.Infrastructure.Services;

public sealed class CsvImportService : ICsvImportService
{
    private readonly ClinicBoardDbContext _dbContext;

    public CsvImportService(ClinicBoardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<CsvImportResult> ImportRevenueAsync(Stream csvStream, string originalFileName, CancellationToken cancellationToken = default)
        => ImportRevenueInternalAsync(csvStream, originalFileName, cancellationToken);

    public Task<CsvImportResult> ImportUtilizationAsync(Stream csvStream, string originalFileName, CancellationToken cancellationToken = default)
        => ImportUtilizationInternalAsync(csvStream, originalFileName, cancellationToken);

    private async Task<CsvImportResult> ImportRevenueInternalAsync(Stream csvStream, string originalFileName, CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var rowsRead = 0;
        var rowsInserted = 0;

        using var reader = new StreamReader(csvStream, leaveOpen: true);
        string? line;
        var isFirst = true;

        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            rowsRead++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var columns = CsvLineParser.Split(line);
            if (isFirst && LooksLikeHeader(columns, expected: new[] { "date", "organization", "amount" }))
            {
                isFirst = false;
                continue;
            }

            isFirst = false;

            try
            {
                // Expected columns:
                // Date, Organization, Course(optional), OptionalTest(optional), Amount
                var date = ParseDateOnly(GetColumn(columns, 0));
                var organizationName = GetColumn(columns, 1);
                var courseName = GetColumnOrNull(columns, 2);
                var optionalTestName = GetColumnOrNull(columns, 3);
                var amount = ParseDecimal(GetColumn(columns, 4));

                var organization = await GetOrCreateOrganizationAsync(organizationName, cancellationToken);
                var course = string.IsNullOrWhiteSpace(courseName) ? null : await GetOrCreateCourseAsync(courseName!, cancellationToken);
                var optionalTest = string.IsNullOrWhiteSpace(optionalTestName) ? null : await GetOrCreateOptionalTestAsync(optionalTestName!, cancellationToken);

                var record = new RevenueRecord
                {
                    Date = date,
                    OrganizationId = organization.Id,
                    ScreeningCourseId = course?.Id,
                    OptionalTestId = optionalTest?.Id,
                    Amount = amount
                };

                _dbContext.RevenueRecords.Add(record);
                rowsInserted++;
            }
            catch (Exception ex)
            {
                errors.Add($"Row {rowsRead}: {ex.Message}");
            }
        }

        _dbContext.ImportHistories.Add(new ImportHistory
        {
            ImportType = "RevenueCsv",
            OriginalFileName = originalFileName,
            RowsRead = rowsRead,
            RowsInserted = rowsInserted,
            Notes = errors.Count == 0 ? null : string.Join(" | ", errors.Take(10))
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return new CsvImportResult(rowsRead, rowsInserted, errors);
    }

    private async Task<CsvImportResult> ImportUtilizationInternalAsync(Stream csvStream, string originalFileName, CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var rowsRead = 0;
        var rowsInserted = 0;

        using var reader = new StreamReader(csvStream, leaveOpen: true);
        string? line;
        var isFirst = true;

        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            rowsRead++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var columns = CsvLineParser.Split(line);
            if (isFirst && LooksLikeHeader(columns, expected: new[] { "date", "organization", "equipmenttype", "count" }))
            {
                isFirst = false;
                continue;
            }

            isFirst = false;

            try
            {
                // Expected columns:
                // Date, Organization, EquipmentType(CT/MRI), Count
                var date = ParseDateOnly(GetColumn(columns, 0));
                var organizationName = GetColumn(columns, 1);
                var equipmentType = NormalizeEquipmentType(GetColumn(columns, 2));
                var count = ParseInt(GetColumn(columns, 3));

                var organization = await GetOrCreateOrganizationAsync(organizationName, cancellationToken);

                var record = new UtilizationRecord
                {
                    Date = date,
                    OrganizationId = organization.Id,
                    EquipmentType = equipmentType,
                    Count = count
                };

                _dbContext.UtilizationRecords.Add(record);
                rowsInserted++;
            }
            catch (Exception ex)
            {
                errors.Add($"Row {rowsRead}: {ex.Message}");
            }
        }

        _dbContext.ImportHistories.Add(new ImportHistory
        {
            ImportType = "UtilizationCsv",
            OriginalFileName = originalFileName,
            RowsRead = rowsRead,
            RowsInserted = rowsInserted,
            Notes = errors.Count == 0 ? null : string.Join(" | ", errors.Take(10))
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return new CsvImportResult(rowsRead, rowsInserted, errors);
    }

    private static bool LooksLikeHeader(IReadOnlyList<string> columns, string[] expected)
    {
        if (columns.Count < expected.Length)
            return false;

        var normalized = columns.Select(c => c.Trim().Trim('"').ToLowerInvariant()).ToArray();
        return expected.All(e => normalized.Any(c => c.Contains(e, StringComparison.OrdinalIgnoreCase)));
    }

    private async Task<Organization> GetOrCreateOrganizationAsync(string name, CancellationToken cancellationToken)
    {
        name = name.Trim();
        var existing = await _dbContext.Organizations.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        if (existing is not null)
            return existing;

        var created = new Organization { Name = name };
        _dbContext.Organizations.Add(created);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return created;
    }

    private async Task<ScreeningCourse> GetOrCreateCourseAsync(string name, CancellationToken cancellationToken)
    {
        name = name.Trim();
        var existing = await _dbContext.ScreeningCourses.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        if (existing is not null)
            return existing;

        var created = new ScreeningCourse { Name = name };
        _dbContext.ScreeningCourses.Add(created);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return created;
    }

    private async Task<OptionalTest> GetOrCreateOptionalTestAsync(string name, CancellationToken cancellationToken)
    {
        name = name.Trim();
        var existing = await _dbContext.OptionalTests.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        if (existing is not null)
            return existing;

        var created = new OptionalTest { Name = name };
        _dbContext.OptionalTests.Add(created);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return created;
    }

    private static string GetColumn(IReadOnlyList<string> columns, int index)
    {
        if (index >= columns.Count)
            throw new InvalidOperationException($"Missing column {index + 1}.");
        return columns[index].Trim();
    }

    private static string? GetColumnOrNull(IReadOnlyList<string> columns, int index)
        => index >= columns.Count ? null : columns[index].Trim();

    private static DateOnly ParseDateOnly(string raw)
    {
        raw = raw.Trim().Trim('"');
        if (DateOnly.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;

        if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dt))
            return DateOnly.FromDateTime(dt);

        throw new InvalidOperationException($"Invalid date '{raw}'.");
    }

    private static decimal ParseDecimal(string raw)
    {
        raw = raw.Trim().Trim('"');
        if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var amount))
            return amount;
        if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.CurrentCulture, out amount))
            return amount;
        throw new InvalidOperationException($"Invalid amount '{raw}'.");
    }

    private static int ParseInt(string raw)
    {
        raw = raw.Trim().Trim('"');
        if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            return value;
        throw new InvalidOperationException($"Invalid integer '{raw}'.");
    }

    private static string NormalizeEquipmentType(string raw)
    {
        raw = raw.Trim().Trim('"').ToUpperInvariant();
        return raw switch
        {
            "CT" => "CT",
            "MRI" => "MRI",
            _ => throw new InvalidOperationException($"Unknown EquipmentType '{raw}'. Use CT or MRI.")
        };
    }

    private static class CsvLineParser
    {
        public static IReadOnlyList<string> Split(string line)
        {
            var result = new List<string>();
            var current = new List<char>();
            var inQuotes = false;

            for (var index = 0; index < line.Length; index++)
            {
                var ch = line[index];
                if (ch == '"')
                {
                    if (inQuotes && index + 1 < line.Length && line[index + 1] == '"')
                    {
                        current.Add('"');
                        index++;
                        continue;
                    }

                    inQuotes = !inQuotes;
                    continue;
                }

                if (ch == ',' && !inQuotes)
                {
                    result.Add(new string(current.ToArray()));
                    current.Clear();
                    continue;
                }

                current.Add(ch);
            }

            result.Add(new string(current.ToArray()));
            return result;
        }
    }
}

