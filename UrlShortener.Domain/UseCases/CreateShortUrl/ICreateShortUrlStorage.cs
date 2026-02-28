namespace UrlShortener.Domain.UseCases.CreateShortUrl;

public interface ICreateShortUrlStorage
{
    Task<string> CreateShortUrl(string longUrl, string shortUrl, string code, CancellationToken cancellationToken); 
}