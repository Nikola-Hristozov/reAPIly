using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class RegisterDtoValidator : AbstractValidator<RegisterRequest>
{
	public RegisterDtoValidator()
	{
		RuleFor(x => x.CustomerName)
			.NotEmpty().WithMessage("Customer name is required.")
			.MaximumLength(100);

		RuleFor(x => x.CustomerEmail)
			.NotEmpty().WithMessage("Email is required.")
			.EmailAddress();

		RuleFor(x => x.Password)
			.NotEmpty().WithMessage("Password is required.")
			.MinimumLength(6);
	}
}
