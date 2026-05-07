namespace ClinicBoard.Web.Models.Import;

public sealed class ImportResultViewModel
{
    public string Title { get; init; } = string.Empty;
    public int RowsRead { get; init; }
    public int RowsInserted { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();
}

