namespace UrlShortener.Domain.UseCases.UpdateShortUrl;

public record UpdateShortenedUrlCommand(string url, int length);