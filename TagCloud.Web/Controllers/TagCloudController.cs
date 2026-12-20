using Microsoft.AspNetCore.Mvc;

namespace TagCloud.Web.Controllers;

[ApiController]
public class TagCloudController : ControllerBase
{
    [HttpGet("/tagcloud")]
    public IActionResult Index()
    {
        return Ok();
    }
}