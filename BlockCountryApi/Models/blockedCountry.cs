namespace BlockedCountryApi.Models
{
    public class BlockedCountry
    {  public string CountryCode { get; set; } = string.Empty;
       public string CountryName { get; set; } = string.Empty;
       public DateTime? ExpiryDate { get; set; } 
    }
}