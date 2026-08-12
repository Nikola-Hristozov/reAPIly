using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class EditItemRequestValidator : AbstractValidator<EditItemRequest>
{
	public EditItemRequestValidator()
	{
		Include(new ItemDtoValidator());

		RuleFor(x => x.Id).NotEmpty();
	}
}
