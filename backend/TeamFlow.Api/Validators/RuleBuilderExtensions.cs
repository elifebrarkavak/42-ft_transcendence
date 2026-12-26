using System.ComponentModel.DataAnnotations;
using FluentValidation;
using TeamFlow.Api.Domain;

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

    // "ADMIN" / "MANAGER" / "MEMBER" (büyük harf, tam eşleşme). Sayı ("0") ya da küçük harf kabul edilmez.
    public static IRuleBuilderOptions<T, string?> ValidOrganizationRole<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(role => Enum.GetNames<OrganizationRole>().Contains(role)).WithErrorCode("INVALID_ROLE");

    // "USER" / "SITE_ADMIN" (büyük harf, tam eşleşme).
    public static IRuleBuilderOptions<T, string?> ValidSiteRole<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(role => Enum.GetNames<SiteRole>().Contains(role)).WithErrorCode("INVALID_ROLE");

    // Enum adı (büyük harf, tam eşleşme): "IN_PROGRESS", "HIGH". Sayı ("1") ya da küçük harf kabul edilmez.
    public static IRuleBuilderOptions<T, string?> ValidEnum<T, TEnum>(this IRuleBuilder<T, string?> rule, string code)
        where TEnum : struct, Enum =>
        rule.Must(value => Enum.GetNames<TEnum>().Contains(value)).WithErrorCode(code);

    // Trim sonrası en fazla max karakter. Kod: MAX_LENGTH_2000 gibi. Boş alan (null) geçer: opsiyonel alanlar için.
    public static IRuleBuilderOptions<T, string?> MaxLength<T>(this IRuleBuilder<T, string?> rule, int max) =>
        rule.Must(value => value is null || value.Trim().Length <= max).WithErrorCode($"MAX_LENGTH_{max}");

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
