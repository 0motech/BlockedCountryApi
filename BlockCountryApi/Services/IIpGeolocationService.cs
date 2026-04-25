namespace BlockedCountriesApi.Services;

public interface IIpGeolocationService
{
    Task<(string CountryCode, string CountryName, string Isp)> GetCountryByIpAsync(string ipAddress);
}