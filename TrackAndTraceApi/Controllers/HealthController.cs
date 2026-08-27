using Microsoft.AspNetCore.Mvc;

namespace TrackAndTraceApi.Controllers
{

    [ApiController]
    [Route("/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { status = "ok" });
        }
    }

}
