using ClinicBoard.Domain.Common;

namespace ClinicBoard.Domain.Entities;

public sealed class ImportHistory : Entity
{
    public DateTimeOffset ImportedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public required string ImportType { get; set; }
    public required string OriginalFileName { get; set; }
    public int RowsRead { get; set; }
    public int RowsInserted { get; set; }
    public string? Notes { get; set; }
}

