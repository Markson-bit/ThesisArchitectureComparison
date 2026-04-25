using Microsoft.AspNetCore.Mvc;
using Products.Api.Services.Interfaces;
namespace Products.Api.Controllers;
[ApiController]
[Route("api/products")]
public class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] int take = Z_Shared.Consts.Take) => Ok(await service.GetProductsAsync(take));
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string phrase = "Product", [FromQuery] int take = Z_Shared.Consts.Take) => Ok(await service.SearchProductsAsync(phrase, take));
}
