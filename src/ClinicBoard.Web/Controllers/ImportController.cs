using ClinicBoard.Application.Abstractions;
using ClinicBoard.Web.Models.Import;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBoard.Web.Controllers;

[Authorize]
public sealed class ImportController : Controller
{
    private readonly ICsvImportService _csvImportService;

    public ImportController(ICsvImportService csvImportService)
    {
        _csvImportService = csvImportService;
    }

    [HttpGet]
    public IActionResult Revenue() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Revenue(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Please select a CSV file.");
            return View();
        }

        await using var stream = file.OpenReadStream();
        var result = await _csvImportService.ImportRevenueAsync(stream, file.FileName, cancellationToken);
        return View("Result", new ImportResultViewModel
        {
            Title = "Revenue import",
            RowsRead = result.RowsRead,
            RowsInserted = result.RowsInserted,
            Errors = result.Errors
        });
    }

    [HttpGet]
    public IActionResult Utilization() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Utilization(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Please select a CSV file.");
            return View();
        }

        await using var stream = file.OpenReadStream();
        var result = await _csvImportService.ImportUtilizationAsync(stream, file.FileName, cancellationToken);
        return View("Result", new ImportResultViewModel
        {
            Title = "Utilization import",
            RowsRead = result.RowsRead,
            RowsInserted = result.RowsInserted,
            Errors = result.Errors
        });
    }
}

