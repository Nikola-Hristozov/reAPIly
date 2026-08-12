using CmsApiLambda.Api.Extensions;
using CmsApiLambda.Api.Filters;
using CmsApiLambda.Application.Services;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;

namespace CmsApiLambda.Api.Endpoints;

public static class ComponentEndpoints
{
	public static IEndpointRouteBuilder MapComponentEndpoints(this IEndpointRouteBuilder app, Func<HttpContext, Guid?> getSub)
	{
		var group = app.MapGroup("/components").WithTags("Admin").UseAutoValidation().RequireAuthorization().RequireJwt();

		group.MapGet("/", async (Guid pageId, HttpContext http, IComponentService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var list = await svc.ListByPageAsync(sub.Value, pageId);
			return Results.Ok(list);
		});

		group.MapGet("/{id:guid}", async (Guid id, HttpContext http, IComponentService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var dto = await svc.GetWithChildrenAsync(sub.Value, id);
			return dto is null ? Results.NotFound() : Results.Ok(dto);
		});

		group.MapPost("/", async (CreateComponentRequest dto, HttpContext http, IComponentService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var created = await svc.CreateAsync(sub.Value, dto);
			return Results.Ok(created);
		});

		group.MapPut("/{id:guid}", async (Guid id, EditComponentRequest dto, HttpContext http, IComponentService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var updated = await svc.UpdateAsync(sub.Value, id, dto);
			return updated is null ? Results.NotFound() : Results.Ok(updated);
		});

		group.MapDelete("/{id:guid}", async (Guid id, HttpContext http, IComponentService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var ok = await svc.DeleteAsync(sub.Value, id);
			return ok ? Results.NotFound() : Results.NoContent();
		});

		return app;
	}
}
