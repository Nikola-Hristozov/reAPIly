using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CmsApiLambda.Data.DbContexts;

public class CmsDbContextFactory : IDesignTimeDbContextFactory<CmsDbContext>
{
	private readonly IConfiguration _config;

	public CmsDbContextFactory(IConfiguration config)
	{
		_config = config;
	}

	public CmsDbContext CreateDbContext(string[] args)
	{
		var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

		var cs = Environment.GetEnvironmentVariable("ConnectionString");

		var options = new DbContextOptionsBuilder<CmsDbContext>()
			.UseSqlServer(cs, sql =>
			{
				sql.MigrationsAssembly(typeof(CmsDbContext).Assembly.FullName);
			})
			.Options;

		return new CmsDbContext(options);
	}
}
