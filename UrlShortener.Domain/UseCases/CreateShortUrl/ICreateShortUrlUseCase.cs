namespace UrlShortener.Domain.UseCases.CreateShortUrl;

public interface ICreateShortUrlUseCase
{
    Task<string> Execute(CreateShortUrlCommand command, CancellationToken cancellationToken); 
}