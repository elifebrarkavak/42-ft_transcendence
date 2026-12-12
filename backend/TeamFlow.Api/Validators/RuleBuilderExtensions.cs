using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace TeamFlow.Api.Validators;

// Birden fazla validator'ın kullandığı kurallar. Hata kodu frontend'in çevirdiği koddur.
public static class RuleBuilderExtensions
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 256; // Identity'nin Email kolonu 256

    private static readonly EmailAddressAttribute EmailAttribute = new();

    // null, "" ve sadece boşluk → REQUIRED.
    public static IRuleBuilderOptions<T, string?> Required<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => !string.IsNullOrWhiteSpace(value)).WithErrorCode("REQUIRED");

    // Aşağıdakiler alan boş değilken çalışır (validator'da When bloğu ile): boş alana tek hata, REQUIRED.

    public static IRuleBuilderOptions<T, string?> ValidName<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(name => name!.Trim().Length <= NameMaxLength).WithErrorCode("MAX_LENGTH_100");

    public static IRuleBuilder<T, string?> ValidEmail<T>(this IRuleBuilder<T, string?> rule)
    {
        rule.Must(email => EmailAttribute.IsValid(email!.Trim())).WithErrorCode("INVALID_EMAIL");
        rule.Must(email => email!.Trim().Length <= EmailMaxLength).WithErrorCode("MAX_LENGTH_256");
        return rule;
    }

    // Tüm parola kuralları birlikte döner: kullanıcı eksiklerin hepsini tek seferde görür.
    public static IRuleBuilder<T, string?> ValidPassword<T>(this IRuleBuilder<T, string?> rule)
    {
        rule.Must(p => p!.Length >= PasswordRules.MinLength).WithErrorCode("PASSWORD_TOO_SHORT");
        rule.Must(p => p!.Length <= PasswordRules.MaxLength).WithErrorCode("MAX_LENGTH_128");
        rule.Must(p => p!.Any(char.IsDigit)).WithErrorCode("PASSWORD_REQUIRES_DIGIT");
        rule.Must(p => p!.Any(char.IsLower)).WithErrorCode("PASSWORD_REQUIRES_LOWERCASE");
        rule.Must(p => p!.Any(char.IsUpper)).WithErrorCode("PASSWORD_REQUIRES_UPPERCASE");
        return rule;
    }
}
