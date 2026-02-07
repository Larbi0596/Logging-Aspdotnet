using Microsoft.AspNetCore.Mvc;

namespace LoggingAPI.Controllers;


[Route("api/[controller]")]
[ApiController]
public class ErrorHandlingController : ControllerBase
{
    [HttpGet("division")]
    public IActionResult GetDivsionResult(int numerator, int denominator)
    {
        try
        {
            int result = numerator / denominator;
            return Ok(result);
        }
        catch (DivideByZeroException)
        {
            return StatusCode(500, "Cannot divide by zero.");
        }
    }


}