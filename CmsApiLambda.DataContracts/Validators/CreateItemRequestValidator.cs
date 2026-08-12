using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class CreateItemRequestValidator : AbstractValidator<CreateItemRequest>
{
	public CreateItemRequestValidator()
	{
		Include(new ItemDtoValidator());
	}
}
