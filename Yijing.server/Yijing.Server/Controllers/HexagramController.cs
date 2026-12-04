using Microsoft.AspNetCore.Mvc;
using Yijing.Hexagram;

namespace Yijing.Controllers;

[ApiController]
[Route("hexagram")]
public sealed class HexagramController : ControllerBase
{
    [HttpGet("auto-cast")]
    [HttpPost("auto-cast")]
    [Produces("text/plain")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public string AutoCast() => HexagramTools.AutoCast();
}
