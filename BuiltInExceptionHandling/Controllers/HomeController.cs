using Microsoft.AspNetCore.Mvc;

namespace BuiltinDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HomeController : ControllerBase
    {
        [HttpGet("throw")]
        public IActionResult Throw() => throw new Exception("Simulated unhandled exception");

        [HttpGet("badarg")]
        public IActionResult BadArg() => throw new ArgumentException("Simulated argument exception");

        [HttpGet("notfound")]
        public IActionResult NotFoundError() => throw new KeyNotFoundException("Simulated not found");

        [HttpGet("ok")]
        public IActionResult OkEndpoint() => Ok(new { message = "All good" });
    }
}
