using FluentValidation;
using UrlShortener.Domain.UseCases.DeleteShortUrl;

namespace UrlShortener.API;

public class DeleteShortUrlCommandValidator:AbstractValidator<DeleteShortUrlCommand>
{
    public DeleteShortUrlCommandValidator()
    {
        RuleFor(s => s.code).NotEmpty().WithMessage("Can not be empty"); 
    }
}