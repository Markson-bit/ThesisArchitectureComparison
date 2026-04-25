using AppMonolithic.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace AppMonolithic.Api.Controllers;
[ApiController]
[Route("api")]
public class MonolithicController(IMonolithicService service) : ControllerBase
{
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetUsersAsync(take));
    }
    [HttpGet("products")]
    public async Task<IActionResult> GetProducts([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetProductsAsync(take));
    }
    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetOrdersAsync(take));
    }
    [HttpGet("orders/details")]
    public async Task<IActionResult> GetOrderDetails([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetOrderDetailsAsync(take));
    }
    [HttpGet("payments")]
    public async Task<IActionResult> GetPayments([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetPaymentsAsync(take));
    }
    [HttpGet("reports/sales")]
    public async Task<IActionResult> GetSalesReport([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetSalesReportAsync(take));
    }
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetDashboardAsync(take));
    }
}
