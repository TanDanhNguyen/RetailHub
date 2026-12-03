
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RetailHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestAuthorizationController : ControllerBase
{
    [HttpGet("public")]
    [AllowAnonymous]
    public IActionResult Public()
    {
        return Ok(new
        {
            message = "Public endpoint",
            authenticated = User.Identity?.IsAuthenticated ?? false
        });
    }

    [HttpGet("staff")]
    [Authorize(Roles = "STAFF,MANAGER,ADMIN")]
    public IActionResult Staff()
    {
        return Ok(new
        {
            message = "You have permission to access staff endpoint",
            email = User.Identity?.Name,
            roles = User.Claims
                .Where(x => x.Type == System.Security.Claims.ClaimTypes.Role)
                .Select(x => x.Value)
        });
    }

    [HttpGet("admin")]
    [Authorize(Roles = "ADMIN")]
    public IActionResult Admin()
    {
        return Ok(new
        {
            message = "You have permission to access admin endpoint",
            email = User.Identity?.Name
        });
    }
}
