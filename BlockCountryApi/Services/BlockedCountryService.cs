using System.Collections.Concurrent;
using BlockedCountryApi.Models;
using BlockedCountryApi.Services;

namespace BlockedCountriesApi.Services;

public class BlockedCountryService : IBlockedCountryService
{
    
    private readonly ConcurrentDictionary<string, BlockedCountry> _blockedCountries = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentQueue<BlockedAttemptLog> _attemptLogs = new();

    public bool BlockCountry(string countryCode, string countryName)
    {
        var country = new BlockedCountry 
        { 
            CountryCode = countryCode.ToUpper(), 
            CountryName = countryName 
        };
        return _blockedCountries.TryAdd(countryCode.ToUpper(), country);
    }

    public bool TemporarilyBlockCountry(string countryCode, string countryName, int durationMinutes)
    {
        if (_blockedCountries.ContainsKey(countryCode.ToUpper()))
            return false; 

        var country = new BlockedCountry 
        { 
            CountryCode = countryCode.ToUpper(), 
            CountryName = countryName,
            ExpiryDate = DateTime.UtcNow.AddMinutes(durationMinutes)
        };
        
        return _blockedCountries.TryAdd(countryCode.ToUpper(), country);
    }

    public bool UnblockCountry(string countryCode)
    {
        return _blockedCountries.TryRemove(countryCode.ToUpper(), out _);
    }

    public IEnumerable<BlockedCountry> GetBlockedCountries(int page, int pageSize, string? searchTerm)
    {
        var query = _blockedCountries.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(c => 
                c.CountryCode.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || 
                c.CountryName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderBy(c => c.CountryCode)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize);
    }

    public bool IsCountryBlocked(string countryCode)
    {
        if (_blockedCountries.TryGetValue(countryCode.ToUpper(), out var country))
        {
         
            if (country.ExpiryDate.HasValue && country.ExpiryDate.Value <= DateTime.UtcNow)
            {
                UnblockCountry(countryCode);
                return false;
            }
            return true;
        }
        return false;
    }

    public void RemoveExpiredBlocks()
    {
        var expiredCodes = _blockedCountries.Values
            .Where(c => c.ExpiryDate.HasValue && c.ExpiryDate.Value <= DateTime.UtcNow)
            .Select(c => c.CountryCode)
            .ToList();

        foreach (var code in expiredCodes)
        {
            UnblockCountry(code);
        }
    }

    public void LogAttempt(string ipAddress, string countryCode, bool isBlocked, string userAgent)
    {
        var log = new BlockedAttemptLog
        {
            IpAddress = ipAddress,
            CountryCode = countryCode,
            IsBlocked = isBlocked,
            UserAgent = userAgent,
            Timestamp = DateTime.UtcNow
        };
        _attemptLogs.Enqueue(log);
    }

    public IEnumerable<BlockedAttemptLog> GetLogs(int page, int pageSize)
    {
        return _attemptLogs.OrderByDescending(l => l.Timestamp)
                           .Skip((page - 1) * pageSize)
                           .Take(pageSize);
    }
}