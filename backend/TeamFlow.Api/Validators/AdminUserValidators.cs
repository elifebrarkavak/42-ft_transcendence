using FluentValidation;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Validators;

public class AdminUserQueryValidator : AbstractValidator<AdminUserQuery>
{
    public const int SearchMaxLength = 100;

    public AdminUserQueryValidator()
    {
        // page / pageSize kuralları PageQuery ile aynı (MIN_1, RANGE_1_100).
        Include(new PageQueryValidator());

        RuleFor(x => x.Search)
            .Must(search => search!.Trim().Length <= SearchMaxLength)
            .WithErrorCode("MAX_LENGTH_100")
            .When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

public class AdminUpdateUserRequestValidator : AbstractValidator<AdminUpdateUserRequest>
{
    public AdminUpdateUserRequestValidator()
    {
        RuleFor(x => x.Name).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Name), () => RuleFor(x => x.Name).ValidName());

        RuleFor(x => x.Email).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Email), () => RuleFor(x => x.Email).ValidEmail());
    }
}

public class UpdateSiteRoleRequestValidator : AbstractValidator<UpdateSiteRoleRequest>
{
    public UpdateSiteRoleRequestValidator()
    {
        RuleFor(x => x.Role).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Role), () => RuleFor(x => x.Role).ValidSiteRole());
    }
}
