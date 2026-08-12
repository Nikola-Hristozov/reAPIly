using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class CreateSiteRequestValidator : AbstractValidator<CreateSiteRequest>
{
	public CreateSiteRequestValidator()
	{
		Include(new SiteDtoValidator());
	}
}
