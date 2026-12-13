
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ReservatioanWebApplication.Controllers;

[ApiVersion(1)]
[ApiController]
[Route("v{v:apiversion}/[controller]/[action]")]
public class DoctorsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok();
    }

    [HttpGet]
    public IActionResult GetById(Guid id)
    {
        return Ok();
    }
}
