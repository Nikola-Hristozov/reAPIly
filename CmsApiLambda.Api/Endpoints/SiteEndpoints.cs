using AutoMapper;
using CmsApiLambda.Api.Extensions;
using CmsApiLambda.Api.Filters;
using CmsApiLambda.Application.Services;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;

namespace CmsApiLambda.Api.Endpoints;

public static class SiteEndpoints
{
	public static IEndpointRouteBuilder MapSiteEndpoints(this IEndpointRouteBuilder app, Func<HttpContext, Guid?> getSub)
	{
		var group = app.MapGroup("/sites").WithTags("Admin").UseAutoValidation().RequireAuthorization().RequireJwt();

		group.MapGet("/", async (HttpContext http, ISiteService svc, IMapper mapper) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var sites = await svc.ListAsync(sub.Value);
			return Results.Ok(sites);
		});

		group.MapGet("/{id:guid}", async (Guid id, HttpContext http, ISiteService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var site = await svc.GetAsync(sub.Value, id);
			return site is null ? Results.NotFound() : Results.Ok(site);
		});

		group.MapPost("/", async (CreateSiteRequest dto, HttpContext http, ISiteService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var created = await svc.CreateAsync(sub.Value, dto);
			return Results.Ok(created);
		});

		group.MapPut("/{id:guid}", async (Guid id, EditSiteRequest dto, HttpContext http, ISiteService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var updated = await svc.UpdateAsync(sub.Value, id, dto);
			return updated is null ? Results.NotFound() : Results.Ok(updated);
		});

		group.MapDelete("/{id:guid}", async (Guid id, HttpContext http, ISiteService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var ok = await svc.DeleteAsync(sub.Value, id);
			return ok ? Results.NoContent() : Results.NotFound();
		});

		return app;
	}
}
