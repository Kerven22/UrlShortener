using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrlShortener.Storage.Entities;

namespace UrlShortener.Storage.Configurations;

public class ShorteneredUrlConfiguration:IEntityTypeConfiguration<ShortenedUrl>
{
    public void Configure(EntityTypeBuilder<ShortenedUrl> builder)
    {
        builder.HasKey(u => u.Id);
        builder.HasIndex(u => u.Code).IsUnique(); 
    }
}