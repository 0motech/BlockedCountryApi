using BlockedCountriesApi.Services;
using Xunit;

namespace BlockedCountriesApi.Tests;

public class BlockedCountryServiceTests
{
    private readonly BlockedCountryService _service;

    public BlockedCountryServiceTests()
    {
        _service = new BlockedCountryService();
    }

    [Fact]
    public void BlockCountry_ShouldReturnTrue_WhenCountryIsNew()
    {
        
        var result = _service.BlockCountry("EG", "Egypt");

        
        Assert.True(result);
        Assert.True(_service.IsCountryBlocked("EG"));
    }

    [Fact]
    public void BlockCountry_ShouldReturnFalse_WhenCountryAlreadyBlocked()
    {
        
        _service.BlockCountry("US", "United States");

        
        var result = _service.BlockCountry("US", "United States");

        
        Assert.False(result); 
    }

    [Fact]
    public void UnblockCountry_ShouldReturnTrue_WhenCountryExists()
    {
        
        _service.BlockCountry("FR", "France");

        
        var result = _service.UnblockCountry("FR");

        
        Assert.True(result);
        Assert.False(_service.IsCountryBlocked("FR"));
    }
}
