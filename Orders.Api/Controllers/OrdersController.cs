using Microsoft.AspNetCore.Mvc;
using Orders.Api.Services.Interfaces;
namespace Orders.Api.Controllers;
[ApiController]
[Route("api/orders")]
public class OrdersController(IOrderService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetOrdersAsync(take));
    }
    [HttpGet("details")]
    public async Task<IActionResult> GetDetails([FromQuery] int take = Z_Shared.Consts.Take)
    {
        return Ok(await service.GetOrderDetailsAsync(take));
    }
}
