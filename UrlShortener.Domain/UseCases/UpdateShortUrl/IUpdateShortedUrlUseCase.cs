using UrlShortener.Domain.DtoModels;

namespace UrlShortener.Domain.UseCases.UpdateShortUrl;

public interface IUpdateShortedUrlUseCase
{
    Task<ShortenerdUrlDto> Execute(UpdateShortenedUrlCommand command, CancellationToken cancellationToken); 
}