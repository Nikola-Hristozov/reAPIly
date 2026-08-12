using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class EditPageRequestValidator : AbstractValidator<EditPageRequest>
{
	public EditPageRequestValidator()
	{
		Include(new PageDtoValidator());

		RuleFor(x => x.Id).NotEmpty();
	}
}
