namespace UrlShortener.Domain.Services;

public interface IShortenerUrlService
{
    Task<string> GenerateUniqueCode(int lenght);
}