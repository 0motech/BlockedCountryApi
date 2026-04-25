using BlockedCountryApi.Models;
using BlockedCountryApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace BlockedCountriesApi.Controllers;

[ApiController]
[Route("api/countries")]
public class CountriesController : ControllerBase
{
    private readonly IBlockedCountryService _blockedCountryService;

    public CountriesController(IBlockedCountryService blockedCountryService)
    {
        _blockedCountryService = blockedCountryService;
    }

    [HttpPost("block")]
    public IActionResult BlockCountry([FromBody] string countryCode)
    {
        if (string.IsNullOrWhiteSpace(countryCode) || !Regex.IsMatch(countryCode, "^[A-Za-z]{2}$"))
            return BadRequest("Invalid country code format. Provide a 2-letter code.");

    
        var success = _blockedCountryService.BlockCountry(countryCode, $"Country-{countryCode.ToUpper()}");
        
        if (!success)
            return Conflict("Country is already blocked.");

        return Ok(new { Message = $"{countryCode.ToUpper()} blocked successfully." });
    }

    [HttpDelete("block/{countryCode}")]
    public IActionResult UnblockCountry(string countryCode)
    {
        var success = _blockedCountryService.UnblockCountry(countryCode);
        
        if (!success)
            return NotFound("Country is not blocked.");

        return Ok(new { Message = $"{countryCode.ToUpper()} unblocked successfully." });
    }

    [HttpGet("blocked")]
    public IActionResult GetBlockedCountries([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        if (page < 1 || pageSize < 1) return BadRequest("Page and pageSize must be greater than 0.");

        var countries = _blockedCountryService.GetBlockedCountries(page, pageSize, search);
        return Ok(countries);
    }

    [HttpPost("temporal-block")]
    public IActionResult TemporalBlock([FromBody] TemporalBlockRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CountryCode) || !Regex.IsMatch(request.CountryCode, "^[A-Za-z]{2}$"))
            return BadRequest("Invalid country code format");

        if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
            return BadRequest("Duration must be between 1 and 1440 minutes");

        var success = _blockedCountryService.TemporarilyBlockCountry(request.CountryCode, $"Country-{request.CountryCode.ToUpper()}", request.DurationMinutes);

        if (!success)
            return Conflict("Country is already temporarily or permanently blocked");

        return Ok(new { Message = $"{request.CountryCode.ToUpper()} temporarily blocked for {request.DurationMinutes} minutes." });
    }
}