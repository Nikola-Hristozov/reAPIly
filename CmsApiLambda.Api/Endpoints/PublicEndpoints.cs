using AutoMapper;
using CmsApiLambda.Api.Extensions;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.DataContracts.DTOs.Models;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Api.Endpoints;

public static class PublicEndpoints
{
	public static IEndpointRouteBuilder MapPublicEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/public").WithTags("Public").RequireApiKey();

		group.MapGet("/sites/{id:guid}", async (Guid id, CmsDbContext db, IMapper mapper, HttpContext http) =>
		{
			var ok = await ResolveSubscriptionFromApiKeyAsync(http, db);
			if (!ok) return Results.Unauthorized();

			var site = await db.Sites
				.AsNoTracking()
				.Where(s => s.Id == id && s.Status == "published")
				.Include(s => s.Pages.Where(p => p.Status == "published"))
					.ThenInclude(p => p.Components)
						.ThenInclude(c => c.Items)
				.Include(s => s.Pages.Where(p => p.Status == "published"))
					.ThenInclude(p => p.Components)
						.ThenInclude(c => c.ChildComponents)
							.ThenInclude(cc => cc.Items)
				.AsSplitQuery()
				.FirstOrDefaultAsync();

			return site is null ? Results.NotFound() : Results.Ok(mapper.Map<SiteDto>(site));
		});

		group.MapGet("/pages/{id:guid}", async (Guid id, CmsDbContext db, IMapper mapper, HttpContext http) =>
		{
			var ok = await ResolveSubscriptionFromApiKeyAsync(http, db);
			if (!ok) return Results.Unauthorized();

			var page = await db.Pages
				.AsNoTracking()
				.Where(p => p.Id == id && p.Status == "published" && p.Site.Status == "published")
				.Include(p => p.ChildPages.Where(cp => cp.Status == "published"))
				.Include(p => p.Components).ThenInclude(c => c.Items)
				.Include(p => p.Components).ThenInclude(c => c.ChildComponents).ThenInclude(cc => cc.Items)
				.AsSplitQuery()
				.FirstOrDefaultAsync();

			return page is null ? Results.NotFound() : Results.Ok(mapper.Map<PageDto>(page));
		});

		group.MapGet("/sites/{siteId:guid}/pages/by-slug/{slug}", async (Guid siteId, string slug, CmsDbContext db, IMapper mapper, HttpContext http) =>
		{
			var ok = await ResolveSubscriptionFromApiKeyAsync(http, db);
			slug = Uri.UnescapeDataString(slug ?? string.Empty).Replace("\\", "/").Trim('/');
			if (!ok) return Results.Unauthorized();

			var page = await db.Pages
				.AsNoTracking()
				.Include(p => p.ChildPages.Where(cp => cp.Status == "published"))
				.Include(p => p.Components).ThenInclude(c => c.Items)
				.Include(p => p.Components).ThenInclude(c => c.ChildComponents).ThenInclude(cc => cc.Items)
				.Where(p => p.SiteId == siteId && p.Slug == slug && p.Status == "published" && p.Site.Status == "published")
				.AsSplitQuery()
				.FirstOrDefaultAsync();

			return page is null ? Results.NotFound() : Results.Ok(mapper.Map<PageDto>(page));
		});

		return app;
	}

	private static async Task<bool> ResolveSubscriptionFromApiKeyAsync(HttpContext http, CmsDbContext db)
	{
		var apiKey = http.Request.Headers["X-Api-Key"].FirstOrDefault();
		if (string.IsNullOrWhiteSpace(apiKey)) return false;

		var parts = apiKey.Split('.', 2, StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length != 2) return false;
		if (!Guid.TryParseExact(parts[0], "N", out var keyId)) return false;

		var sub = await db.Subscriptions.FirstOrDefaultAsync(s => s.ApiKeyId == keyId && s.ApiKeyHash != null);
		if (sub is null) return false;

		try
		{
			if (!BCrypt.Net.BCrypt.Verify(apiKey, sub.ApiKeyHash)) return false;
		}
		catch (BCrypt.Net.SaltParseException)
		{
			return false;
		}

		db.CurrentSubscriptionId = sub.Id;
		return true;
	}
}
