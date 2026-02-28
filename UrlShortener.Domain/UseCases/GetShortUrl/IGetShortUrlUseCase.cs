using UrlShortener.Domain.DtoModels;

namespace UrlShortener.Domain.UseCases.GetShortUrl;

public interface IGetShortUrlUseCase
{
    Task<ShortenerdUrlDto?> Execute(GetShortedUrlCommand command, CancellationToken cancellationToken); 
}