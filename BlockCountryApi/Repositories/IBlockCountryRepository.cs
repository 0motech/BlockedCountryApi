using BlockedCountryApi.Models;

namespace BlockedCountriesApi.Repositories
{
    public interface IBlockedCountryRepository
    {
      
        bool BlockCountry(string countryCode, string countryName);
        bool UnblockCountry(string countryCode);
        bool IsCountryBlocked(string countryCode);
        
       
        IEnumerable<BlockedCountry> GetBlockedCountries(int page, int pageSize, string? search);
        
      
        bool BlockCountryTemporarily(string countryCode, int durationMinutes);
        void RemoveExpiredTemporalBlocks(); 
        
        
        void LogAttempt(BlockedAttemptLog log);
        IEnumerable<BlockedAttemptLog> GetLogs(int page, int pageSize);
    }
}