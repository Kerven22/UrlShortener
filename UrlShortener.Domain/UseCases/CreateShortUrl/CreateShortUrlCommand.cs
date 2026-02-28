namespace UrlShortener.Domain.UseCases.CreateShortUrl;

public record CreateShortUrlCommand(string Scheme, string HostName, string LongUrl, int LengthShortUrl); 