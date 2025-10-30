using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ILoggerExceptionHandling.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("success")]
        public IActionResult Success() => Ok(new { message = "All good" });

        [HttpGet("dividebyzero")]
        public IActionResult DivideByZero()
        {
            int a = 5, b = 0;
            var r = a / b; // DivideByZeroException
            return Ok(r);
        }

        [HttpGet("notfound")]
        public IActionResult NotFoundError() => throw new KeyNotFoundException("Requested item not found (simulated).");

        [HttpGet("badarg")]
        public IActionResult BadArg() => throw new ArgumentException("Invalid argument (simulated).");

        [HttpPost("validate")]
        public IActionResult Validate([FromBody] SampleDto dto)
        {
            if (dto == null) throw new ArgumentException("Request body missing or invalid JSON.");
            if (dto.Age == 999) throw new ArgumentException("Age 999 is not allowed (test).");
            return Ok(new { received = dto });
        }
    }

    public class SampleDto
    {
        [Required]
        public string? Name { get; set; }

        [Range(1, 120)]
        public int Age { get; set; }
    }
}
