using Microsoft.AspNetCore.Mvc;

namespace TasksApi.Controllers;

[ApiController]
[Route("api/time")]

public class TimeController: ControllerBase
{
    private readonly IConfiguration _config;
    private readonly ILogger _logger;

    public TimeController(IConfiguration config, ILogger<TimeController>logger)
    {
        _config = config;
        _logger = logger;
    }
    
    [HttpGet()]
    public IActionResult DateNow()
    {
        var now = DateTime.UtcNow;
        var owner = _config["AppInfo:Owner"];
        
        return Ok(new { now, owner });
    }
    
    [HttpGet("add")]
    public IActionResult AddDays([FromQuery] int days)
    {
        
        _logger.LogInformation("Adding day {day}", days);
        
        if (days < -365 || days > 365)
        {
            return BadRequest(new { error = "Параметр 'days' должен быть в диапазоне от -365 до 365." });
        }

        var now = DateTime.UtcNow;
        var resultDate = now.AddDays(days);

        return Ok(new { resultDate });
    }
}   