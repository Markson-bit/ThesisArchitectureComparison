using Microsoft.AspNetCore.Mvc;
using Payments.Api.Services.Interfaces;
namespace Payments.Api.Controllers;
[ApiController]
[Route("api/payments")]
public class PaymentsController(IPaymentService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPayments([FromQuery] int take = Z_Shared.Consts.Take) => Ok(await service.GetPaymentsAsync(take));
}
