using Microsoft.AspNetCore.Mvc;

namespace TasksApi.Controllers;

[ApiController]
[Route("[controller]")]

public class OrderController(ILogger<OrderController> logger) : ControllerBase
{
    [HttpGet(Name = "GetOrder")]
    public string Hello(string name)
    {
        logger.LogInformation("Поздоровались с {Name}", name);
        return $"Привет, {name}! Сервер работает.";
    }
}