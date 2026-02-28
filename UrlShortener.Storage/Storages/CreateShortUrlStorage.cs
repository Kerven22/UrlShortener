using UrlShortener.Domain.UseCases.CreateShortUrl;
using UrlShortener.Storage.DatabaseContexts;
using UrlShortener.Storage.Entities;
using UrlShortener.Storage.Providers;

namespace UrlShortener.Storage.Storages;

public class CreateShortUrlStorage(
    IGuidProvider _guidProvider,
    IMomentProvider _momentProvider,
    UrlShortenerDbContext _dbContext):ICreateShortUrlStorage
{
    public async Task<string> CreateShortUrl(string longUrl,string shortUrl, string code, CancellationToken cancellationToken)
    {
        var shortenedUrl = new ShortenedUrl()
        {
            Id = _guidProvider.Create,
            LongUrl = longUrl,
            ShortUrl = shortUrl,
            Code = code,
            CreatedAt = _momentProvider.GetDate
        };

        await _dbContext.ShortenedUrls.AddAsync(shortenedUrl, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return shortenedUrl.ShortUrl;
    }
}