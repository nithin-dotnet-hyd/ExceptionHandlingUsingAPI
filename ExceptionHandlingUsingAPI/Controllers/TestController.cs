using Microsoft.AspNetCore.Mvc;

namespace ExceptionHandlingUsingAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("dividebyzero")]
        public IActionResult DivideByZero()
        {
            int x = 5, y = 0;
            int result = x / y; // triggers DivideByZeroException
            return Ok(result);
        }

        [HttpGet("notfound")]
        public IActionResult NotFoundError()
        {
            throw new KeyNotFoundException("The requested record was not found.");
        }

        [HttpGet("badrequest")]
        public IActionResult BadRequestError()
        {
            throw new ArgumentException("Invalid argument supplied.");
        }

        [HttpGet("unhandled")]
        public IActionResult UnhandledError()
        {
            throw new Exception("Something unexpected occurred.");
        }

        [HttpGet("success")]
        public IActionResult Success()
        {
            return Ok(new { message = "No errors, success!" });
        }
    }
}
