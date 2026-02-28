using FluentValidation;

namespace UrlShortener.Domain.UseCases.UpdateShortUrl;

public class UpdateShortenedUrlCommandVlaidator:AbstractValidator<UpdateShortenedUrlCommand>
{
    public UpdateShortenedUrlCommandVlaidator()
    {
        RuleFor(s => s.url).NotEmpty().WithMessage("url can not be empty!"); 
    }
}