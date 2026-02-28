using FluentValidation;

namespace UrlShortener.Domain.UseCases.CreateShortUrl;

public class CreateShortUrlCommandValidation:AbstractValidator<CreateShortUrlCommand>
{
    public CreateShortUrlCommandValidation()
    {
        RuleFor(url => url.LengthShortUrl).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Length url can not be empty")
            .GreaterThan(0).WithMessage("Length url can not be less than 0")
            .LessThan(15).WithMessage("Length url shoul be less than 15 charackter");

        RuleFor(url => url.LongUrl)
            .NotEmpty().WithMessage("url can not be empty");
    }   
}