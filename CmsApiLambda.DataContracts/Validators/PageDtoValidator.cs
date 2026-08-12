using CmsApiLambda.DataContracts.DTOs.Models;
using FluentValidation;
using System.Text.RegularExpressions;

namespace CmsApiLambda.DataContracts.Validators;

public class PageDtoValidator : AbstractValidator<PageDto>
{
	private static readonly Regex SlugPathRegex =
		new(@"^[a-z0-9]+(?:-[a-z0-9]+)*(?:/[a-z0-9]+(?:-[a-z0-9]+)*)*$", RegexOptions.Compiled);

	private static readonly string[] AllowedStatus = { "draft", "published", "archived" };

	public PageDtoValidator()
	{
		RuleFor(x => x.SiteId).NotEmpty();

		RuleFor(x => x.Title)
			.NotEmpty().WithMessage("Title is required.")
			.MaximumLength(160);

		RuleFor(x => x.PageType)
			.NotEmpty().WithMessage("Type is required.")
			.MaximumLength(50);

		RuleFor(x => x.Slug)
			.NotEmpty().WithMessage("Slug is required.")
			.Must(s => SlugPathRegex.IsMatch(s)).WithMessage("Slug must be lowercase, dash-separated, may include '/'.")
			.MaximumLength(200);

		RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);

		RuleFor(x => x.Status)
			.NotEmpty()
			.Must(s => AllowedStatus.Contains(s)).WithMessage("Status must be draft, published or archived.");
	}
}
