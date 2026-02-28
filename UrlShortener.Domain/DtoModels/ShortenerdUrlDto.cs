namespace UrlShortener.Domain.DtoModels;

public class ShortenerdUrlDto
{
    public string LongUrl { get; set; } = string.Empty;
    public string ShortUrl { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty; 
}