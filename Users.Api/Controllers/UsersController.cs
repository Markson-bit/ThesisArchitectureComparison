using Microsoft.AspNetCore.Mvc;
using Users.Api.Services.Interfaces;

namespace Users.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] int take = Z_Shared.Consts.Take) => Ok(await service.GetUsersAsync(take));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var result = await service.GetUserAsync(id);
        return result is null ? NotFound() : Ok(result);
    }
}
