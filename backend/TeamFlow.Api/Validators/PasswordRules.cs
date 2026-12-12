namespace TeamFlow.Api.Validators;

// Parola kuralları tek yerde: validator ve Identity ayarı (Program.cs) aynı sayıları kullanır.
// Identity kontrolü yedek olarak çalışmaya devam eder.
public static class PasswordRules
{
    public const int MinLength = 8;
    public const int MaxLength = 128;
}
