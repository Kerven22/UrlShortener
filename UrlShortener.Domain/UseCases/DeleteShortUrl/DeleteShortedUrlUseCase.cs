using FluentValidation;
using UrlShortener.Domain.Services;

namespace UrlShortener.Domain.UseCases.DeleteShortUrl;

public class DeleteShortedUrlUseCase(
    IValidator<DeleteShortUrlCommand> _validator,
    ICheckExistingShortUrl _checkExistingShortUrl,
    IDeleteShortedUrlStorage _storage):IDeleteShortedUrlUseCase
{
    public async Task Execute(DeleteShortUrlCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        if (!await _checkExistingShortUrl.ShortUrlExists(command.code))
        {
            
        }
        await _storage.Delete(command.code); 
    }
}