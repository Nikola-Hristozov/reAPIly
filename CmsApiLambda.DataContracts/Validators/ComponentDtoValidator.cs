using CmsApiLambda.DataContracts.DTOs.Models;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class ComponentDtoValidator : AbstractValidator<ComponentDto>
{
	public ComponentDtoValidator()
	{
		RuleFor(x => x.PageId).NotEmpty();

		RuleFor(x => x.Name)
			.NotEmpty().WithMessage("Component name is required.")
			.MaximumLength(120);

		RuleFor(x => x.ComponentType)
			.NotEmpty().WithMessage("Component type is required.")
			.MaximumLength(50);

		RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
	}
}
