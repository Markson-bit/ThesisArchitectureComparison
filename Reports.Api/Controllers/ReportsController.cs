using Microsoft.AspNetCore.Mvc;
using Reports.Api.Services.Interfaces;

namespace Reports.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(IReportService service) : ControllerBase
{
    [HttpGet("sales-http")]
    public async Task<IActionResult> GetSalesReportFromApis([FromQuery] int take = Z_Shared.Consts.Take) => Ok(await service.GetSalesReportFromApisAsync(take));

    [HttpGet("dashboard-http")]
    public async Task<IActionResult> GetDashboardFromApis([FromQuery] int take = Z_Shared.Consts.Take) => Ok(await service.GetDashboardFromApisAsync(take));
}
