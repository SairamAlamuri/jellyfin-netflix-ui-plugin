using Microsoft.AspNetCore.Mvc;

namespace JellyfinNetflixUi.Api;

[ApiController]
[Route("NetflixUi")]
public class ThemeController : ControllerBase
{
    [HttpGet("theme.css")]
    [Produces("text/css")]
    public ContentResult GetThemeCss()
    {
        var css = Plugin.Instance?.GetActiveCss() ?? string.Empty;
        return Content(css, "text/css");
    }
}
