using FluentValidation;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Validators;

// Org oluşturma ve düzenleme aynı kuralı kullanır: name zorunlu, trim sonrası en fazla 100.
public class OrganizationRequestValidator : AbstractValidator<OrganizationRequest>
{
    public OrganizationRequestValidator()
    {
        RuleFor(x => x.Name).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Name), () => RuleFor(x => x.Name).ValidName());
    }
}

public class AddMemberRequestValidator : AbstractValidator<AddMemberRequest>
{
    public AddMemberRequestValidator()
    {
        RuleFor(x => x.Email).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Email), () => RuleFor(x => x.Email).ValidEmail());

        RuleFor(x => x.Role).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Role), () => RuleFor(x => x.Role).ValidOrganizationRole());
    }
}

public class UpdateMemberRoleRequestValidator : AbstractValidator<UpdateMemberRoleRequest>
{
    public UpdateMemberRoleRequestValidator()
    {
        RuleFor(x => x.Role).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Role), () => RuleFor(x => x.Role).ValidOrganizationRole());
    }
}
