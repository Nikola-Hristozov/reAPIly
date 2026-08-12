using CmsApiLambda.Api.Endpoints;
using CmsApiLambda.Application.Mappers;
using CmsApiLambda.Application.Services;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.DataContracts.Validators;
using CmsApiLambda.Infrastructure.Options;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

var jwtSecret = builder.Configuration["JWT_SECRET"]
		?? throw new InvalidOperationException("JWT_SECRET is not configured.");

builder.Services.AddOptions<JwtOptions>()
	.Configure(o => o.Secret = jwtSecret)
	.Validate(o => !string.IsNullOrWhiteSpace(o.Secret), "JWT_SECRET is required.")
	.ValidateOnStart();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "ReAPIly API",
		Version = "v1",
		Description = "Headless CMS + Public API за фронтенд екипи"
	});

	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Description = "Въведи: Bearer {JWT}",
		In = ParameterLocation.Header,
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "JWT",
		Reference = new OpenApiReference
		{
			Type = ReferenceType.SecurityScheme,
			Id = "Bearer"
		}
	});
	c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
	{
		Name = "X-Api-Key",
		Description = "API ключ за публичните ендпойнти",
		In = ParameterLocation.Header,
		Type = SecuritySchemeType.ApiKey,
		Scheme = "ApiKey",
		Reference = new OpenApiReference
		{
			Type = ReferenceType.SecurityScheme,
			Id = "ApiKey"
		}
	});
});

var connectionString = builder.Configuration["ConnectionString"]
		?? throw new InvalidOperationException("ConnectionString is not configured.");

builder.Services.AddOptions<DbOptions>()
	.Configure(o => o.ConnectionString = connectionString)
	.Validate(o => !string.IsNullOrWhiteSpace(o.ConnectionString), "ConnectionString is required.")
	.ValidateOnStart();

var isTesting = builder.Environment.IsEnvironment("Testing");

if (isTesting)
{
	builder.Services.AddDbContext<CmsDbContext>(opt =>
		opt.UseInMemoryDatabase("cms_tests"));
}
else
{
	builder.Services.AddDbContext<CmsDbContext>(opt =>
		opt.UseSqlServer(connectionString));
}

builder.Services
	.AddAuthentication("Bearer")
	.AddJwtBearer("Bearer", o =>
	{
		o.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = false,
			ValidateAudience = false,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
		};
	});

builder.Services.AddAuthorization();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<CmsMappingProfile>());
builder.Services.AddValidatorsFromAssemblyContaining<LoginDtoValidator>();

builder.Services.AddCors(o =>
{
	o.AddPolicy("AllowFrontend", p =>
		p.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISiteService, SiteService>();
builder.Services.AddScoped<IPageService, PageService>();
builder.Services.AddScoped<IComponentService, ComponentService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

app.UseCors("AllowFrontend");
app.UseAuthentication();

app.UseSwagger();
app.UseSwaggerUI(o =>
{
	o.SwaggerEndpoint("/swagger/v1/swagger.json", "ReAPIly API v1");
	o.RoutePrefix = "swagger";
	o.DocumentTitle = "ReAPIly API Docs";
});

app.Use(async (context, next) =>
{
	var db = context.RequestServices.GetRequiredService<CmsDbContext>();
	if (Guid.TryParse(context.User.FindFirst("subscriptionId")?.Value, out var subId))
		db.CurrentSubscriptionId = subId;
	await next();
});

app.UseAuthorization();

static Guid? GetSubscriptionId(HttpContext http) =>
	Guid.TryParse(http.User.FindFirst("subscriptionId")?.Value, out var id) ? id : null;

app.MapAuthEndpoints(GetSubscriptionId);
app.MapSiteEndpoints(GetSubscriptionId);
app.MapPageEndpoints(GetSubscriptionId);
app.MapComponentEndpoints(GetSubscriptionId);
app.MapItemEndpoints(GetSubscriptionId);
app.MapDashboardEndpoints(GetSubscriptionId);
app.MapSubscriptionTypeEndpoints();
app.MapPublicEndpoints();


app.Run();

public partial class Program { }
