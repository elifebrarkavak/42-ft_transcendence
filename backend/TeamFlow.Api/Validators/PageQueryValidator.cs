using FluentValidation;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Validators;

// Kodlar TaskController'daki eski elle kontrolle aynı: MIN_1, RANGE_1_100.
public class PageQueryValidator : AbstractValidator<PageQuery>
{
    public PageQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithErrorCode("MIN_1");
        RuleFor(x => x.PageSize).InclusiveBetween(1, PageQuery.MaxPageSize).WithErrorCode("RANGE_1_100");
    }
}
