using FluentValidation;

namespace UrlShortener.Domain.UseCases.GetShortUrl;

public class GetShortedUrlCommandValidator:AbstractValidator<GetShortedUrlCommand>
{
    public GetShortedUrlCommandValidator()
    {
        RuleFor(c => c.code).NotEmpty().WithMessage("Incorrect url"); 
    }
}