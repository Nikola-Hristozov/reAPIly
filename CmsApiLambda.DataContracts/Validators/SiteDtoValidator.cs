using CmsApiLambda.DataContracts.DTOs.Models;
using FluentValidation;
using System.Text.RegularExpressions;

namespace CmsApiLambda.DataContracts.Validators;

public class SiteDtoValidator : AbstractValidator<SiteDto>
{
	private static readonly Regex DomainRegex = new(@"^(?=.{1,253}$)(?!-)([A-Za-z0-9-]{1,63}(?<!-)\.)+[A-Za-z]{2,}$", RegexOptions.Compiled);

	private static readonly string[] AllowedStatus = { "draft", "published", "archived" };

	public SiteDtoValidator()
	{
		RuleFor(x => x.Name)
			.NotEmpty().WithMessage("Site name is required.")
			.MaximumLength(120);

		RuleFor(x => x.Domain)
			.NotEmpty().WithMessage("Domain is required.")
			.Must(d => DomainRegex.IsMatch(d)).WithMessage("Domain must be a valid host name (e.g., example.com).")
			.Must(d => !d.StartsWith("http://") && !d.StartsWith("https://"))
			.WithMessage("Do not include protocol in domain.");

		RuleFor(x => x.Status)
			.NotEmpty()
			.Must(s => AllowedStatus.Contains(s)).WithMessage("Status must be draft, published or archived.");

		RuleFor(x => x.Version).GreaterThanOrEqualTo(1);
	}
}
