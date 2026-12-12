using FluentValidation;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    // Her alanda önce REQUIRED; alan doluysa diğer kurallar (boş alana tek hata).
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Name).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Name), () => RuleFor(x => x.Name).ValidName());

        RuleFor(x => x.Email).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Email), () => RuleFor(x => x.Email).ValidEmail());

        RuleFor(x => x.Password).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Password), () => RuleFor(x => x.Password).ValidPassword());
    }
}
