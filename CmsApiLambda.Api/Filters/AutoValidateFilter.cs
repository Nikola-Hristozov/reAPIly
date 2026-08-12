using FluentValidation;
using FluentValidation.Results;

namespace CmsApiLambda.Api.Filters;

public sealed class AutoValidateFilter : IEndpointFilter
{
	public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext ctx, EndpointFilterDelegate next)
	{
		var sp = ctx.HttpContext.RequestServices;

		var allFailures = new List<ValidationFailure>();

		foreach (var arg in ctx.Arguments)
		{
			if (arg is null) continue;

			var t = arg.GetType();
			if (!t.IsClass || t == typeof(string)) continue;

			var genericValidatorType = typeof(IValidator<>).MakeGenericType(t);
			var validatorObj = sp.GetService(genericValidatorType) as IValidator;
			if (validatorObj is null) continue;

			var context = new ValidationContext<object>(arg);
			var result = await validatorObj.ValidateAsync(context);
			if (!result.IsValid) allFailures.AddRange(result.Errors);
		}

		if (allFailures.Count > 0)
		{
			var problem = allFailures
				.GroupBy(f => f.PropertyName)
				.ToDictionary(
					g => g.Key,
					g => g.Select(f => f.ErrorMessage).ToArray()
				);

			return Results.ValidationProblem(problem, statusCode: StatusCodes.Status400BadRequest);
		}

		return await next(ctx);
	}
}

public static class AutoValidateExtensions
{
	public static TBuilder UseAutoValidation<TBuilder>(this TBuilder builder)
		where TBuilder : IEndpointConventionBuilder
		=> builder.AddEndpointFilter(new AutoValidateFilter());
}
