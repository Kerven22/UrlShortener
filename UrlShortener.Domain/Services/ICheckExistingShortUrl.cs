namespace UrlShortener.Domain.Services;

public interface ICheckExistingShortUrl
{
    Task<bool> ShortUrlExists(string code); 
}