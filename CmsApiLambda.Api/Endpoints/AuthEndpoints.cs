using CmsApiLambda.Api.Extensions;
using CmsApiLambda.Api.Filters;
using CmsApiLambda.Application.Services;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.DataContracts.DTOs.Requests;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace CmsApiLambda.Api.Endpoints;

public static class AuthEndpoints
{
	public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app, Func<HttpContext, Guid?> getSub)
	{
		var group = app.MapGroup("/auth").UseAutoValidation();

		group.MapPost("/register", async (RegisterRequest dto, IAuthService auth) =>
		{
			var result = await auth.RegisterAsync(dto);
			return result.Match(
				ok => Results.Ok(ok),
				err => Results.BadRequest(err)
			);
		}).WithTags("Auth");

		group.MapPost("/login", async (LoginRequest dto, IAuthService auth) =>
		{
			var result = await auth.LoginAsync(dto);
			return result.Match(
				ok => Results.Ok(ok),
				_ => Results.Unauthorized()
			);
		}).WithTags("Auth");

		group.MapPost("/api-keys/issue", async (CmsDbContext db, HttpContext http) =>
		{
			var subId = getSub(http);
			if (subId is null) return Results.Unauthorized();

			var sub = await db.Subscriptions.FirstOrDefaultAsync(s => s.Id == subId.Value);
			if (sub is null) return Results.Unauthorized();

			var keyId = Guid.NewGuid();
			var secret = NewApiSecret();
			var rawKey = $"{keyId:N}.{secret}";

			sub.ApiKeyId = keyId;
			sub.ApiKeyHash = BCrypt.Net.BCrypt.HashPassword(rawKey);
			sub.ApiKeyLast4 = rawKey.Length >= 4 ? rawKey[^4..] : rawKey;
			sub.ApiKeyCreatedAt = DateTime.UtcNow;

			await db.SaveChangesAsync();

			return Results.Ok(new
			{
				apiKey = rawKey,
				last4 = sub.ApiKeyLast4,
				createdAt = sub.ApiKeyCreatedAt
			});
		}).WithTags("Admin").RequireAuthorization().RequireJwt();

		group.MapPost("/api-keys/revoke", async (CmsDbContext db, HttpContext http) =>
		{
			var subId = getSub(http);
			if (subId is null) return Results.Unauthorized();

			var sub = await db.Subscriptions.FirstOrDefaultAsync(s => s.Id == subId.Value);
			if (sub is null) return Results.Unauthorized();

			sub.ApiKeyId = null;
			sub.ApiKeyHash = null;
			sub.ApiKeyLast4 = null;
			sub.ApiKeyCreatedAt = null;

			await db.SaveChangesAsync();
			return Results.NoContent();
		}).WithTags("Admin").RequireAuthorization().RequireJwt();

		group.MapGet("/api-keys", async (CmsDbContext db, HttpContext http) =>
		{
			var subId = getSub(http);
			if (subId is null) return Results.Unauthorized();

			var sub = await db.Subscriptions.AsNoTracking().FirstOrDefaultAsync(s => s.Id == subId.Value);
			if (sub is null) return Results.Unauthorized();

			return Results.Ok(new
			{
				hasKey = sub.ApiKeyHash != null,
				last4 = sub.ApiKeyLast4,
				createdAt = sub.ApiKeyCreatedAt
			});
		}).WithTags("Admin").RequireAuthorization().RequireJwt();

		static string NewApiSecret(int byteLen = 24)
		{
			var bytes = RandomNumberGenerator.GetBytes(byteLen);
			return Convert.ToBase64String(bytes)
				.TrimEnd('=')
				.Replace('+', '-')
				.Replace('/', '_');
		}

		return app;
	}
}
