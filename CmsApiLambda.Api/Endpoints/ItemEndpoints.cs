using CmsApiLambda.Api.Extensions;
using CmsApiLambda.Api.Filters;
using CmsApiLambda.Application.Services;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;

namespace CmsApiLambda.Api.Endpoints;

public static class ItemEndpoints
{
	public static IEndpointRouteBuilder MapItemEndpoints(this IEndpointRouteBuilder app, Func<HttpContext, Guid?> getSub)
	{
		var group = app.MapGroup("/items").WithTags("Admin").UseAutoValidation().RequireAuthorization().RequireJwt();

		group.MapGet("/", async (Guid componentId, HttpContext http, IItemService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var items = await svc.ListByComponentAsync(sub.Value, componentId);
			return Results.Ok(items);
		});

		group.MapGet("/{id:guid}", async (Guid id, HttpContext http, IItemService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var dto = await svc.GetAsync(sub.Value, id);
			return dto is null ? Results.NotFound() : Results.Ok(dto);
		});

		group.MapPost("/", async (CreateItemRequest dto, HttpContext http, IItemService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var created = await svc.CreateAsync(sub.Value, dto);
			return Results.Ok(created);
		});

		group.MapPut("/{id:guid}", async (Guid id, EditItemRequest dto, HttpContext http, IItemService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var updated = await svc.UpdateAsync(sub.Value, id, dto);
			return updated is null ? Results.NotFound() : Results.Ok(updated);
		});

		group.MapDelete("/{id:guid}", async (Guid id, HttpContext http, IItemService svc) =>
		{
			var sub = getSub(http); if (sub is null) return Results.Unauthorized();
			var ok = await svc.DeleteAsync(sub.Value, id);
			return ok ? Results.NoContent() : Results.NotFound();
		});

		return app;
	}
}
