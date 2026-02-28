using UrlShortener.Domain.DtoModels;

namespace UrlShortener.Domain.UseCases.UpdateShortUrl;

public interface IUpdateShortenedUrlStorage
{
    Task<ShortenerdUrlDto> UpdateUrl(string url, CancellationToken cancellationToken); 
}