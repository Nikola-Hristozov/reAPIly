using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class CreatePageRequestValidator : AbstractValidator<CreatePageRequest>
{
	public CreatePageRequestValidator()
	{
		Include(new PageDtoValidator());
	}
}
