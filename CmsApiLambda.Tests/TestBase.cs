using AutoMapper;
using Bogus;
using CmsApiLambda.Application.Mappers;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CmsApiLambda.Tests;

public abstract class TestBase
{
	protected static DbContextOptions<CmsDbContext> NewDbOptions() =>
		new DbContextOptionsBuilder<CmsDbContext>()
			.UseInMemoryDatabase(databaseName: $"cms_tests_{Guid.NewGuid()}")
			.EnableSensitiveDataLogging()
			.Options;

	protected static CmsDbContext NewDbContext(DbContextOptions<CmsDbContext> opts) =>
		new CmsDbContext(opts);

	protected static IMapper NewMapper()
	{
		// Use the same profile the application registers in Program.cs, so unit tests
		// exercise the real mapping configuration instead of a hand-rolled subset of it.
		var cfg = new MapperConfiguration(c => c.AddProfile<CmsMappingProfile>());
		cfg.AssertConfigurationIsValid();
		return cfg.CreateMapper();
	}

	protected static IOptions<JwtOptions> Jwt(string secret = "super_secret_key_for_tests_1234567890") =>
		Options.Create(new JwtOptions { Secret = secret });

	protected static Faker Faker() => new Faker();
}
