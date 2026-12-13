using Microsoft.AspNetCore.Mvc;

namespace TasksApi.Controllers;

[ApiController]
[Route("api/lab")]
public class DebugLabController(ILogger<DebugLabController> logger) : ControllerBase
{
    // GET /api/lab/average?numbers=10&numbers=20&numbers=30
    [HttpGet("average")]
    public IActionResult Average([FromQuery] int[] numbers)
    {
        if (numbers.Length == 0)
        {
            return BadRequest("Передайте хотя бы одно число");
        }
        var sum = Sum(numbers);
        var avg = (double)sum / numbers.Length;
        logger.LogInformation("Среднее {Count} чисел = {Avg}", numbers.Length, avg);
        return Ok(new { sum, avg });
    }

    private int Sum(int[] numbers)
    {
        int total = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            total += numbers[i];
        }
        return total;
    }
}