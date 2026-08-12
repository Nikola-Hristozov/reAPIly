using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class EditSiteRequestValidator : AbstractValidator<EditSiteRequest>
{
	public EditSiteRequestValidator()
	{
		Include(new SiteDtoValidator());

		RuleFor(x => x.Id).NotEmpty();
	}
}
