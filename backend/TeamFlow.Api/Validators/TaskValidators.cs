using FluentValidation;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Validators;

// Task alanlarının ortak sınırları.
public static class TaskRules
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 5000;
}

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Title),
            () => RuleFor(x => x.Title).MaxLength(TaskRules.TitleMaxLength));

        RuleFor(x => x.Description).MaxLength(TaskRules.DescriptionMaxLength);

        When(x => x.Priority is not null,
            () => RuleFor(x => x.Priority).ValidEnum<CreateTaskRequest, TaskPriority>("INVALID_PRIORITY"));

        // Plan 8: deadline oluştururken geçmiş olamaz (düzenlerken kontrol yok: geciken task'ın tarihi kalabilir).
        RuleFor(x => x.Deadline)
            .Must(deadline => deadline is null || UtcDate.ToUtc(deadline.Value) > DateTime.UtcNow)
            .WithErrorCode("DEADLINE_IN_PAST");
    }
}

public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Title),
            () => RuleFor(x => x.Title).MaxLength(TaskRules.TitleMaxLength));

        RuleFor(x => x.Description).MaxLength(TaskRules.DescriptionMaxLength);

        RuleFor(x => x.Status).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Status),
            () => RuleFor(x => x.Status).ValidEnum<UpdateTaskRequest, TaskItemStatus>("INVALID_STATUS"));

        RuleFor(x => x.Priority).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Priority),
            () => RuleFor(x => x.Priority).ValidEnum<UpdateTaskRequest, TaskPriority>("INVALID_PRIORITY"));

        RuleFor(x => x.Version).NotNull().WithErrorCode("REQUIRED");
    }
}

public class UpdateTaskStatusRequestValidator : AbstractValidator<UpdateTaskStatusRequest>
{
    public UpdateTaskStatusRequestValidator()
    {
        RuleFor(x => x.Status).Required();
        When(x => !string.IsNullOrWhiteSpace(x.Status),
            () => RuleFor(x => x.Status).ValidEnum<UpdateTaskStatusRequest, TaskItemStatus>("INVALID_STATUS"));

        RuleFor(x => x.Version).NotNull().WithErrorCode("REQUIRED");
    }
}

// Arama / filtre / sıralama parametreleri. page / pageSize kuralları PageQuery ile aynı (MIN_1, RANGE_1_100).
public class TaskListQueryValidator : AbstractValidator<TaskListQuery>
{
    public const int SearchMaxLength = 100;

    public TaskListQueryValidator()
    {
        Include(new PageQueryValidator());

        When(x => !string.IsNullOrWhiteSpace(x.Search),
            () => RuleFor(x => x.Search).MaxLength(SearchMaxLength));

        When(x => x.Status is not null,
            () => RuleFor(x => x.Status).ValidEnum<TaskListQuery, TaskItemStatus>("INVALID_STATUS"));

        When(x => x.Priority is not null,
            () => RuleFor(x => x.Priority).ValidEnum<TaskListQuery, TaskPriority>("INVALID_PRIORITY"));

        When(x => !string.IsNullOrEmpty(x.SortBy),
            () => RuleFor(x => x.SortBy)
                .Must(sortBy => TaskListQuery.SortFields.Contains(sortBy))
                .WithErrorCode("INVALID_SORT_BY"));

        When(x => !string.IsNullOrEmpty(x.SortDir),
            () => RuleFor(x => x.SortDir)
                .Must(sortDir => TaskListQuery.SortDirections.Contains(sortDir))
                .WithErrorCode("INVALID_SORT_DIR"));
    }
}
