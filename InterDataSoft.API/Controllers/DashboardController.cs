namespace InterDataSoft.API.Controllers;

using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using InterDataSoft.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetGlobalStats()
    {
        var stats = await _dashboardService.GetGlobalStatsAsync();
        return Ok(stats);
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetCompanyStats(int companyId)
    {
        var stats = await _dashboardService.GetCompanyStatsAsync(companyId);
        if (stats == null) return NotFound(new { message = "Entreprise non trouvée." });
        return Ok(stats);
    }
}