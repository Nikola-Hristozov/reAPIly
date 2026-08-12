using CmsApiLambda.DataContracts.DTOs.Models;
using FluentValidation;

namespace CmsApiLambda.DataContracts.Validators;

public class ItemDtoValidator : AbstractValidator<ItemDto>
{
	public ItemDtoValidator()
	{
		RuleFor(x => x.ComponentId).NotEmpty();

		RuleFor(x => x.Name)
			.NotEmpty().WithMessage("Item name is required.")
			.MaximumLength(160);

		RuleFor(x => x.Price)
			.GreaterThanOrEqualTo(0m).WithMessage("Price cannot be negative.");

		RuleFor(x => x.ImageUrl)
			.Must(BeValidHttpUrl).When(x => !string.IsNullOrWhiteSpace(x.ImageUrl))
			.WithMessage("ImageUrl must be a valid http(s) URL.");
	}

	private static bool BeValidHttpUrl(string? url)
	{
		if (string.IsNullOrWhiteSpace(url)) return true;
		return Uri.TryCreate(url, UriKind.Absolute, out var u) &&
			   (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
	}
}
