using System.Text.Json;

namespace BlockedCountriesApi.Services;

public class IpGeolocationService : IIpGeolocationService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<IpGeolocationService> _logger;

    public IpGeolocationService(HttpClient httpClient, IConfiguration configuration, ILogger<IpGeolocationService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<(string CountryCode, string CountryName, string Isp)> GetCountryByIpAsync(string ipAddress)
    {
        try
        {
            var baseUrl = _configuration["GeolocationApi:BaseUrl"];
            var apiKey = _configuration["GeolocationApi:ApiKey"];
            
    
            string url = $"{baseUrl}ipgeo?apiKey={apiKey}&ip={ipAddress}";
            var response = await _httpClient.GetAsync(url);
            
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var jsonDocument = JsonDocument.Parse(content);
            var root = jsonDocument.RootElement;

            var countryCode = root.GetProperty("country_code2").GetString() ?? "UNKNOWN";
            var countryName = root.GetProperty("country_name").GetString() ?? "UNKNOWN";
            var isp = root.TryGetProperty("isp", out var ispElement) ? ispElement.GetString() : "UNKNOWN";

            return (countryCode, countryName, isp!);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching geolocation for IP: {Ip}", ipAddress);
            return ("UNKNOWN", "UNKNOWN", "UNKNOWN");
        }
    }
}