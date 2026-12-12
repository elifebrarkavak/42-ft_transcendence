using FluentValidation;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Validators;

// Login'de sadece boşluk kontrolü: format / parola kuralı söylemek hesap hakkında bilgi verir.
// Yanlış bilgi her durumda 401 INVALID_CREDENTIALS.
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).Required();
        RuleFor(x => x.Password).Required();
    }
}
