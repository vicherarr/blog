using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Portfolio.Contracts;

namespace Portfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<ContactController> _logger;

    public ContactController(IMemoryCache memoryCache, ILogger<ContactController> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    [HttpPost]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult SendContact([FromBody] ContactRequestDto dto)
    {
        var key = $"contact:{HttpContext.Connection.RemoteIpAddress}";
        if (_memoryCache.TryGetValue(key, out _))
        {
            return StatusCode(429, new { message = "Demasiadas solicitudes, intenta nuevamente en unos minutos." });
        }

        _memoryCache.Set(key, true, TimeSpan.FromMinutes(1));
        _logger.LogInformation("Contacto recibido de {Email}: {Message}", dto.Email, dto.Message);
        return Accepted(new { message = "Gracias por tu mensaje, responderé pronto." });
    }
}
