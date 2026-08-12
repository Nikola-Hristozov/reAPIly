using AutoMapper;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.DataContracts.DTOs.Models;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Api.Endpoints;

public static class SubscriptionTypeEndpoints
{
	public static IEndpointRouteBuilder MapSubscriptionTypeEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/subscription-types").WithTags("Auth");

		group.MapGet("/", async (CmsDbContext db, IMapper mapper) =>
		{
			var list = await db.SubscriptionTypes
				.AsNoTracking()
				.OrderBy(t => t.CreatedAt)
				.ToListAsync();

			return Results.Ok(mapper.Map<List<SubscriptionTypeDto>>(list));
		});

		return app;
	}
}
