using BlockedCountriesApi.Services;
using BlockedCountryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlockedCountriesApi.Controllers;

[ApiController]
[Route("api/ip")]
public class IpController : ControllerBase
{
    private readonly IIpGeolocationService _ipGeolocationService;
    private readonly IBlockedCountryService _blockedCountryService;

    public IpController(IIpGeolocationService ipGeolocationService, IBlockedCountryService blockedCountryService)
    {
        _ipGeolocationService = ipGeolocationService;
        _blockedCountryService = blockedCountryService;
    }

    [HttpGet("lookup")]
    public async Task<IActionResult> LookupIp([FromQuery] string? ipAddress)
    {
        
        var ipToLookup = ipAddress ?? HttpContext.Connection.RemoteIpAddress?.ToString();

        if (string.IsNullOrWhiteSpace(ipToLookup))
            return BadRequest("Could not determine IP address");

        var result = await _ipGeolocationService.GetCountryByIpAsync(ipToLookup);
        
        return Ok(new 
        { 
            IpAddress = ipToLookup,
            CountryCode = result.CountryCode,
            CountryName = result.CountryName,
            Isp = result.Isp
        });
    }

    [HttpGet("check-block")]
    public async Task<IActionResult> CheckBlock()
    {
        var callerIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var userAgent = Request.Headers.UserAgent.ToString();

        
        var locationInfo = await _ipGeolocationService.GetCountryByIpAsync(callerIp);
        
        
        var isBlocked = _blockedCountryService.IsCountryBlocked(locationInfo.CountryCode);

        
        _blockedCountryService.LogAttempt(callerIp, locationInfo.CountryCode, isBlocked, userAgent);

        return Ok(new 
        { 
            IpAddress = callerIp,
            CountryCode = locationInfo.CountryCode,
            IsBlocked = isBlocked
        });
    }
}