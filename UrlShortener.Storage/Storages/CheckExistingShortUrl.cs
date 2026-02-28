using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Services;
using UrlShortener.Storage.DatabaseContexts;

namespace UrlShortener.Storage.Storages;

public class CheckExistingShortUrl(
    UrlShortenerDbContext _dbContext):ICheckExistingShortUrl
{
    public async Task<bool> ShortUrlExists(string code)
    {
        return await _dbContext.ShortenedUrls.AnyAsync(s => s.Code == code); 
    }
}