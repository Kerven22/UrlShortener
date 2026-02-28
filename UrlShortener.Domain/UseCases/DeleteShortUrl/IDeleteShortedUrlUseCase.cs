namespace UrlShortener.Domain.UseCases.DeleteShortUrl;

public interface IDeleteShortedUrlUseCase
{
    Task Execute(DeleteShortUrlCommand command, CancellationToken cancellationToken); 
}