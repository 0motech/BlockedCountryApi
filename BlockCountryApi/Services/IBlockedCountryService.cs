using BlockedCountryApi.Models;

namespace BlockedCountryApi.Services;

public interface IBlockedCountryService
{
    bool BlockCountry(string countryCode, string countryName);
    bool TemporarilyBlockCountry(string countryCode, string countryName, int durationMinutes);
    bool UnblockCountry(string countryCode);
    IEnumerable<BlockedCountry> GetBlockedCountries(int page, int pageSize, string? searchTerm);
    bool IsCountryBlocked(string countryCode);
    void RemoveExpiredBlocks();
    
    
    void LogAttempt(string ipAddress, string countryCode, bool isBlocked, string userAgent);
    IEnumerable<BlockedAttemptLog> GetLogs(int page, int pageSize);
}