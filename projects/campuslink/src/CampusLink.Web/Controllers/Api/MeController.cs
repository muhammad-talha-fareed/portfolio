using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusLink.Web.Controllers.Api;

[ApiController, Route("api/me"), Authorize]
public class MeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        userName = User.Identity!.Name,
        roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value)
    });
}
