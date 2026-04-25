using BlockedCountriesApi.Services;
using BlockedCountryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlockedCountriesApi.Controllers;

[ApiController]
[Route("api/logs")]
public class LogsController : ControllerBase
{
    private readonly IBlockedCountryService _blockedCountryService;

    public LogsController(IBlockedCountryService blockedCountryService)
    {
        _blockedCountryService = blockedCountryService;
    }

    [HttpGet("blocked-attempts")]
    public IActionResult GetLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1) return BadRequest("Page and pageSize must be greater than 0.");

        var logs = _blockedCountryService.GetLogs(page, pageSize);
        return Ok(logs);
    }
}
