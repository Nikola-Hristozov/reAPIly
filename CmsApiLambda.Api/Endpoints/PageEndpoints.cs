using CmsApiLambda.Api.Extensions;
using CmsApiLambda.Api.Filters;
using CmsApiLambda.Application.Services;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;

namespace CmsApiLambda.Api.Endpoints;

public static class PageEndpoints
{
	public static IEndpointRouteBuilder MapPageEndpoints(this IEndpointRouteBuilder app, Func<HttpContext, Guid?> getSub)
	{
		var group = app.MapGroup("/pages").WithTags("Admin").UseAutoValidation().RequireAuthorization().RequireJwt();

		group.MapGet("/", async (Guid siteId, HttpContext http, IPageService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var pages = await svc.ListBySiteAsync(sub.Value, siteId);
			return Results.Ok(pages);
		});

		group.MapGet("/{id:guid}", async (Guid id, HttpContext http, IPageService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var page = await svc.GetTreeAsync(sub.Value, id);
			return page is null ? Results.NotFound() : Results.Ok(page);
		});

		group.MapPost("/", async (CreatePageRequest dto, HttpContext http, IPageService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var created = await svc.CreateAsync(sub.Value, dto);
			return Results.Ok(created);
		});

		group.MapPut("/{id:guid}", async (Guid id, EditPageRequest dto, HttpContext http, IPageService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var updated = await svc.UpdateAsync(sub.Value, id, dto);
			return updated is null ? Results.NotFound() : Results.Ok(updated);
		});

		group.MapDelete("/{id:guid}", async (Guid id, HttpContext http, IPageService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var ok = await svc.DeleteAsync(sub.Value, id);
			return ok ? Results.NoContent() : Results.NotFound();
		});

		return app;
	}
}
