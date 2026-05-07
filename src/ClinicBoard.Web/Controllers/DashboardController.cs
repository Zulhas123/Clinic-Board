using ClinicBoard.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBoard.Web.Controllers;

[Authorize]
public sealed class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        var summary = await _dashboardService.GetSummaryAsync(from, to, cancellationToken);
        ViewData["From"] = from;
        ViewData["To"] = to;
        return View(summary);
    }
}

