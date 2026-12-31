using Microsoft.AspNetCore.Mvc;
using Humanizer;
using System.Globalization;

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
    
    [HttpGet("ago")]
    public IActionResult Ago([FromQuery] int hours)
    {
        if (hours < 0 || hours > 720)
        {
            return BadRequest("hours должен быть от 0 до 720");
        }
        
        var moment = DateTime.UtcNow.AddHours(-hours).Humanize(culture: new CultureInfo("ru-RU"));
     
        return Ok(new { text = moment });
    }
}   