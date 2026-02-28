using FluentValidation;
using UrlShortener.Domain.Services;

namespace UrlShortener.Domain.UseCases.CreateShortUrl;

public class CreateShortUrlUseCase(
    IValidator<CreateShortUrlCommand> _validator,
    IShortenerUrlService _shortenerUrlService,
    ICreateShortUrlStorage _storage):ICreateShortUrlUseCase
{
    public async Task<string> Execute(CreateShortUrlCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        var code = await _shortenerUrlService.GenerateUniqueCode(command.LengthShortUrl);

        var shortUrl = $"{command.Scheme}://{command.HostName}/api/{code}"; 
        
        var result = await _storage.CreateShortUrl(command.LongUrl, shortUrl, code, cancellationToken); 
        
        return result; 
    }
}