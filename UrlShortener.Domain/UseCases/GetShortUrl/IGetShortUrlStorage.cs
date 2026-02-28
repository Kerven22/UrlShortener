using UrlShortener.Domain.DtoModels;

namespace UrlShortener.Domain.UseCases.GetShortUrl;

public interface IGetShortUrlStorage
{
    Task<ShortenerdUrlDto?> GetLongUrlForRedirect(string code, CancellationToken cancellationToken); 
}