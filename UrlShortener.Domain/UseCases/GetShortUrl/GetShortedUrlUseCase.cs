using FluentValidation;
using UrlShortener.Domain.DtoModels;

namespace UrlShortener.Domain.UseCases.GetShortUrl;

public class GetShortedUrlUseCase(
    IValidator<GetShortedUrlCommand> _validator,
    IGetShortUrlStorage _storage):IGetShortUrlUseCase
{
    public async Task<ShortenerdUrlDto?> Execute(GetShortedUrlCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        return await _storage.GetLongUrlForRedirect(command.code, cancellationToken);
    }
}