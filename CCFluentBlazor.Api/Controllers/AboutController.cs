using CCFluentBlazor.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CCFluentBlazor.Api.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("about")]
    public sealed class AboutController(IReleaseVersionProvider releaseVersionProvider) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Content(
                releaseVersionProvider.GetReleaseVersion(),
                "text/plain");
        }
    }
}
