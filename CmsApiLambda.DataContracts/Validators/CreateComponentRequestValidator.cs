using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class CreateComponentRequestValidator : AbstractValidator<CreateComponentRequest>
{
	public CreateComponentRequestValidator()
	{
		Include(new ComponentDtoValidator());
	}
}
