using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.DtoModels;
using UrlShortener.Domain.UseCases.GetShortUrl;
using UrlShortener.Storage.DatabaseContexts;

namespace UrlShortener.Storage.Storages;

public class GetShorteneredUrlStorage(UrlShortenerDbContext _dbContext):IGetShortUrlStorage
{
    public async Task<ShortenerdUrlDto?> GetLongUrlForRedirect(string code, CancellationToken cancellationToken)
    {
        return await _dbContext.ShortenedUrls.Select(s => new ShortenerdUrlDto()
        {
            Code = s.Code,
            LongUrl = s.LongUrl,
            ShortUrl = s.ShortUrl
        }).FirstOrDefaultAsync(cancellationToken);

    }
}