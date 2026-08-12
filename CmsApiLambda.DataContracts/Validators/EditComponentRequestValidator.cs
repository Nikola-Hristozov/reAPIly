using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class EditComponentRequestValidator : AbstractValidator<EditComponentRequest>
{
	public EditComponentRequestValidator()
	{
		Include(new ComponentDtoValidator());

		RuleFor(x => x.Id).NotEmpty();
	}
}
