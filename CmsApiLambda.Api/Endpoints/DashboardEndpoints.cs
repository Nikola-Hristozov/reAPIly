using CmsApiLambda.Api.Extensions;
using CmsApiLambda.Application.Services;

namespace CmsApiLambda.Api.Endpoints;

public static class DashboardEndpoints
{
	public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app, Func<HttpContext, Guid?> getSub)
	{
		app.MapGet("/dashboard", async (HttpContext http, IDashboardService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var metrics = await svc.GetMetricsAsync(sub.Value);
			return Results.Ok(metrics);
		}).WithTags("Admin").RequireAuthorization().RequireJwt();

		return app;
	}
}
