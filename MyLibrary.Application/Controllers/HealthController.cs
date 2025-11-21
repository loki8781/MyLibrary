using Microsoft.AspNetCore.Mvc;

namespace MyLibrary.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("MyLibrary API is running");
    }
}
