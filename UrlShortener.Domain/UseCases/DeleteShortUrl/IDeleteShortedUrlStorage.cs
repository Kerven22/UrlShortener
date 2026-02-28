namespace UrlShortener.Domain.UseCases.DeleteShortUrl;

public interface IDeleteShortedUrlStorage
{
    Task Delete(string code); 
}