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
    
    [HttpGet("discount")]
    public IActionResult Discount([FromQuery] decimal price, [FromQuery] int percent)
    {
        if (price <= 0 || percent <= 0 || percent > 100)
        {
            return BadRequest("Цена должна быть больше 0, а процент скидки — в диапазоне от 1 до 100.");
        }
        
        var discount = price * (percent / (decimal)100);
        var final = price - discount;
        return Ok(new { price, percent, discount, final });
    }
}