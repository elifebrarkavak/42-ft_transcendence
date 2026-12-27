using FluentValidation;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Validators;

// name zorunlu, trim sonrası en fazla 100; description opsiyonel, en fazla 2000.
public class ProjectRequestValidator : AbstractValidator<ProjectRequest>
{
    public const int DescriptionMaxLength = 2000;

    public ProjectRequestValidator()
    {
        RuleFor(x => x.Name).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Name), () => RuleFor(x => x.Name).ValidName());

        RuleFor(x => x.Description).MaxLength(DescriptionMaxLength);
    }
}

// PUT: aynı kurallar + version zorunlu (son okunan değer; eskiyse 409).
public class UpdateProjectRequestValidator : AbstractValidator<UpdateProjectRequest>
{
    public UpdateProjectRequestValidator()
    {
        Include(new ProjectRequestValidator());
        RuleFor(x => x.Version).NotNull().WithErrorCode("REQUIRED");
    }
}
