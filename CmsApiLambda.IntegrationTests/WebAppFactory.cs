using Bogus;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CmsApiLambda.IntegrationTests;

public class WebAppFactory : WebApplicationFactory<Program>
{
	public readonly Faker Faker = new();
	public static readonly Guid SeedPlanId = Guid.Parse("11111111-1111-1111-1111-111111111111");

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder.UseEnvironment("Testing");

		builder.ConfigureAppConfiguration((ctx, cfg) =>
		{
			cfg.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["JWT_SECRET"] = "test-only-signing-key-not-used-in-production",
				["JWT_ISSUER"] = "cms-tests",
				["JWT_AUDIENCE"] = "cms-clients",
				["JWT_EXP_MINUTES"] = "10080",
				// Not a real connection string: the "Testing" environment wires up
				// EF Core's InMemory provider below, but Program.cs validates that a
				// ConnectionString value is present regardless of environment.
				["ConnectionString"] = "InMemory"
			});
		});

		// Program.cs reads JWT_SECRET/ConnectionString synchronously from configuration
		// before WebApplicationFactory's ConfigureAppConfiguration hook takes effect, so
		// these must also be set as real process environment variables here. The
		// ConnectionString value is never actually used for a connection: the "Testing"
		// environment check in Program.cs swaps in the EF Core InMemory provider instead.
		Environment.SetEnvironmentVariable("JWT_SECRET", "test-only-signing-key-not-used-in-production");
		Environment.SetEnvironmentVariable("ConnectionString", "InMemory");

		builder.ConfigureServices(services =>
		{
			services.RemoveAll(typeof(CmsDbContext));
			services.RemoveAll(typeof(DbContextOptions<CmsDbContext>));
			services.RemoveAll(typeof(IDbContextFactory<CmsDbContext>));

			services.AddSingleton<InMemoryDatabaseRoot>();

			services.AddDbContext<CmsDbContext>((sp, opt) =>
			{
				var root = sp.GetRequiredService<InMemoryDatabaseRoot>();
				opt.UseInMemoryDatabase("cms_integration", root);
				opt.EnableSensitiveDataLogging();
			});

			using var sp = services.BuildServiceProvider();
			using var scope = sp.CreateScope();
			var db = scope.ServiceProvider.GetRequiredService<CmsDbContext>();
			db.Database.EnsureCreated();

			if (!db.SubscriptionTypes.Any())
			{
				db.SubscriptionTypes.Add(new SubscriptionTypeEntity
				{
					Id = SeedPlanId,
					Name = "Free",
					Price = 0m
				});
				db.SaveChanges();
			}
		});
	}
}
