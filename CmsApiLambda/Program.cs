using AutoMapper;
using CmsApiLambda;
using CmsApiLambda.Data;
using CmsApiLambda.DTOs;
using CmsApiLambda.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = Environment.GetEnvironmentVariable("JWT_SECRET");

builder.Services.AddAuthorization();

// Get DB credentials from environment variables
var dbHost = Environment.GetEnvironmentVariable("DB_HOST");
var dbName = Environment.GetEnvironmentVariable("DB_NAME");
var dbUser = Environment.GetEnvironmentVariable("DB_USER");
var dbPass = Environment.GetEnvironmentVariable("DB_PASS");

//TODO update when deplying
var connectionString = "Server=.;Database=reapily;Trusted_Connection=True;TrustServerCertificate=True;";

// --- DbContext ---
builder.Services.AddDbContext<CmsDbContext>(options =>
	options.UseSqlServer(connectionString));

// --- JWT Authentication ---
builder.Services.AddAuthentication("Bearer")
	.AddJwtBearer("Bearer", options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = false,
			ValidateAudience = false,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
		};
	});

builder.Services.AddAutoMapper(typeof(CmsMappingProfile));

builder.Services.AddAuthorization();

var app = builder.Build();

// --- Minimal API Endpoints ---

// Register
app.MapPost("/register", async (RegisterDto dto, CmsDbContext db) =>
{
	// Check if user already exists
	if (await db.Subscriptions.AnyAsync(s => s.CustomerEmail == dto.CustomerEmail))
		return Results.BadRequest("Email already registered.");

	// Hash password (simple example, use proper hashing in prod!)
	var passwordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password));

	var subscription = new SubscriptionEntity
	{
		Id = Guid.NewGuid(),
		CustomerName = dto.CustomerName,
		CustomerEmail = dto.CustomerEmail,
		PasswordHash = passwordHash,
		SubscriptionTypeId = dto.SubscriptionTypeId,
		SubscriptionEndDate = DateTime.UtcNow.AddYears(1),
		CreatedAt = DateTime.UtcNow
	};

	db.Subscriptions.Add(subscription);
	await db.SaveChangesAsync();

	// Generate JWT
	var token = GenerateJwt(subscription.Id, jwtKey);

	return Results.Ok(new AuthResultDto
	{
		Token = token,
		Expiration = DateTime.UtcNow.AddHours(1),
		SubscriptionId = subscription.Id
	});
});

// Login
app.MapPost("/login", async (LoginDto dto, CmsDbContext db) =>
{
	var subscription = await db.Subscriptions.FirstOrDefaultAsync(s => s.CustomerEmail == dto.CustomerEmail);
	if (subscription == null) return Results.Unauthorized();

	var passwordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password));
	if (subscription.PasswordHash != passwordHash) return Results.Unauthorized();

	var token = GenerateJwt(subscription.Id, jwtKey);

	return Results.Ok(new AuthResultDto
	{
		Token = token,
		Expiration = DateTime.UtcNow.AddHours(1),
		SubscriptionId = subscription.Id
	});
});

// Helper to get subscriptionId from JWT claim
Guid? GetSubscriptionId(HttpContext http) =>
	Guid.TryParse(http.User.FindFirst("subscriptionId")?.Value, out var id) ? id : null;

// -------------------- SITES --------------------

// Get all sites for the subscriber
app.MapGet("/sites", async (CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var sites = await db.Sites
		.Where(s => s.SubscriptionId == subscriptionId)
		.ToListAsync();

	return Results.Ok(mapper.Map<List<SiteDto>>(sites));
});

// Get a site by id
app.MapGet("/sites/{id:guid}", async (Guid id, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var site = await db.Sites
		.Where(s => s.Id == id && s.SubscriptionId == subscriptionId)
		.FirstOrDefaultAsync();

	return site != null ? Results.Ok(mapper.Map<SiteDto>(site)) : Results.NotFound();
});

// Create a site
app.MapPost("/sites", async (SiteDto siteDto, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var site = mapper.Map<SiteEntity>(siteDto);
	site.Id = Guid.NewGuid();
	site.SubscriptionId = subscriptionId.Value;
	site.CreatedAt = site.UpdatedAt = DateTime.UtcNow;

	db.Sites.Add(site);
	await db.SaveChangesAsync();

	return Results.Ok(mapper.Map<SiteDto>(site));
});

// Update a site
app.MapPut("/sites/{id:guid}", async (Guid id, SiteDto siteDto, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var site = await db.Sites.FirstOrDefaultAsync(s => s.Id == id && s.SubscriptionId == subscriptionId);
	if (site == null) return Results.NotFound();

	mapper.Map(siteDto, site);
	site.UpdatedAt = DateTime.UtcNow;

	await db.SaveChangesAsync();
	return Results.Ok(mapper.Map<SiteDto>(site));
});

// Delete a site
app.MapDelete("/sites/{id:guid}", async (Guid id, CmsDbContext db, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var site = await db.Sites.FirstOrDefaultAsync(s => s.Id == id && s.SubscriptionId == subscriptionId);
	if (site == null) return Results.NotFound();

	db.Sites.Remove(site);
	await db.SaveChangesAsync();
	return Results.NoContent();
});

// -------------------- PAGES --------------------

// Get all pages for a subscriber
app.MapGet("/pages", async (Guid siteId, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var pages = await db.Pages
		.Where(p => p.Site.SubscriptionId == subscriptionId && p.SiteId == siteId)
		.ToListAsync();

	return Results.Ok(mapper.Map<List<PageDto>>(pages));
});

// Get a page by id
app.MapGet("/pages/{id:guid}", async (Guid id, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var page = await db.Pages
		.Include(p => p.Site)
		.FirstOrDefaultAsync(p => p.Id == id && p.Site.SubscriptionId == subscriptionId);

	return page != null ? Results.Ok(mapper.Map<PageDto>(page)) : Results.NotFound();
});

// Create page
app.MapPost("/pages", async (PageDto pageDto, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var site = await db.Sites.FirstOrDefaultAsync(s => s.Id == pageDto.SiteId && s.SubscriptionId == subscriptionId);
	if (site == null) return Results.BadRequest("Invalid site.");

	var page = mapper.Map<PageEntity>(pageDto);
	page.Id = Guid.NewGuid();
	page.CreatedAt = page.UpdatedAt = DateTime.UtcNow;

	db.Pages.Add(page);
	await db.SaveChangesAsync();

	return Results.Ok(mapper.Map<PageDto>(page));
});

// Update page
app.MapPut("/pages/{id:guid}", async (Guid id, PageDto pageDto, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var page = await db.Pages
		.Include(p => p.Site)
		.FirstOrDefaultAsync(p => p.Id == id && p.Site.SubscriptionId == subscriptionId);

	if (page == null) return Results.NotFound();

	mapper.Map(pageDto, page);
	page.UpdatedAt = DateTime.UtcNow;

	await db.SaveChangesAsync();
	return Results.Ok(mapper.Map<PageDto>(page));
});

// Delete page
app.MapDelete("/pages/{id:guid}", async (Guid id, CmsDbContext db, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var page = await db.Pages
		.Include(p => p.Site)
		.FirstOrDefaultAsync(p => p.Id == id && p.Site.SubscriptionId == subscriptionId);

	if (page == null) return Results.NotFound();

	db.Pages.Remove(page);
	await db.SaveChangesAsync();
	return Results.Ok();
});

// -------------------- CATEGORIES --------------------

// Get component by id
app.MapGet("/categories/{id:guid}", async (Guid id, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var component = await db.Components
		.Include(c => c.Site)
		.FirstOrDefaultAsync(c => c.Id == id && c.Site.SubscriptionId == subscriptionId);

	return component != null ? Results.Ok(mapper.Map<ComponentDto>(component)) : Results.NotFound();
});

// Get all categories
app.MapGet("/categories", async (Guid siteId, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
    var subscriptionId = GetSubscriptionId(http);
    if (subscriptionId == null) return Results.Unauthorized();

    var categories = await db.Components
        .Where(c => c.Site.SubscriptionId == subscriptionId && c.SiteId == siteId)
        .ToListAsync();

    return Results.Ok(mapper.Map<List<ComponentDto>>(categories));
});

// Create component
app.MapPost("/categories", async (ComponentDto componentDto, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var site = await db.Sites.FirstOrDefaultAsync(s => s.Id == componentDto.SiteId && s.SubscriptionId == subscriptionId);
	if (site == null) return Results.BadRequest("Invalid site.");

	var component = mapper.Map<ComponentEntity>(componentDto);
	component.Id = Guid.NewGuid();
	component.CreatedAt = DateTime.UtcNow;

	db.Components.Add(component);
	await db.SaveChangesAsync();

	return Results.Ok(mapper.Map<ComponentDto>(component));
});

// Update component
app.MapPut("/categories/{id:guid}", async (Guid id, ComponentDto componentDto, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var component = await db.Components
		.Include(c => c.Site)
		.FirstOrDefaultAsync(c => c.Id == id && c.Site.SubscriptionId == subscriptionId);

	if (component == null) return Results.NotFound();

	mapper.Map(componentDto, component);
	await db.SaveChangesAsync();

	return Results.Ok(mapper.Map<ComponentDto>(component));
});

// Delete component
app.MapDelete("/categories/{id:guid}", async (Guid id, CmsDbContext db, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var component = await db.Components
		.Include(c => c.Site)
		.FirstOrDefaultAsync(c => c.Id == id && c.Site.SubscriptionId == subscriptionId);

	if (component == null) return Results.NotFound();

	db.Components.Remove(component);
	await db.SaveChangesAsync();
	return Results.Ok();
});

// -------------------- ITEMS --------------------

// Get all items
app.MapGet("/items", async (Guid componentId, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var items = await db.Items
		.Include(i => i.Component)
		.ThenInclude(c => c.Site)
		.Where(i => i.Component.Id == componentId && i.Component.Site.SubscriptionId == subscriptionId)
		.ToListAsync();

	return Results.Ok(mapper.Map<List<ItemDto>>(items));
});

// Get item by id
app.MapGet("/items/{id:guid}", async (Guid id, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var item = await db.Items
		.Include(i => i.Component)
		.ThenInclude(c => c.Site)
		.FirstOrDefaultAsync(i => i.Id == id && i.Component.Site.SubscriptionId == subscriptionId);

	return item != null ? Results.Ok(mapper.Map<ItemDto>(item)) : Results.NotFound();
});


// Create item
app.MapPost("/items", async (ItemDto itemDto, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var component = await db.Components
		.Include(c => c.Site)
		.FirstOrDefaultAsync(c => c.Id == itemDto.ComponentId && c.Site.SubscriptionId == subscriptionId);

	if (component == null) return Results.BadRequest("Invalid component.");

	var item = mapper.Map<ItemEntity>(itemDto);
	item.Id = Guid.NewGuid();
	item.CreatedAt = DateTime.UtcNow;

	db.Items.Add(item);
	await db.SaveChangesAsync();

	return Results.Ok(mapper.Map<ItemDto>(item));
});


// Update item
app.MapPut("/items/{id:guid}", async (Guid id, ItemDto itemDto, CmsDbContext db, IMapper mapper, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var item = await db.Items
		.Include(i => i.Component)
		.ThenInclude(c => c.Site)
		.FirstOrDefaultAsync(i => i.Id == id && i.Component.Site.SubscriptionId == subscriptionId);

	if (item == null) return Results.NotFound();

	mapper.Map(itemDto, item);
	await db.SaveChangesAsync();

	return Results.Ok(mapper.Map<ItemDto>(item));
});

// Delete item
app.MapDelete("/items/{id:guid}", async (Guid id, CmsDbContext db, HttpContext http) =>
{
	var subscriptionId = GetSubscriptionId(http);
	if (subscriptionId == null) return Results.Unauthorized();

	var item = await db.Items
		.Include(i => i.Component)
		.ThenInclude(c => c.Site)
		.FirstOrDefaultAsync(i => i.Id == id && i.Component.Site.SubscriptionId == subscriptionId);

	if (item == null) return Results.NotFound();

	db.Items.Remove(item);
	await db.SaveChangesAsync();
	return Results.Ok();
});


string GenerateJwt(Guid subscriptionId, string key)
{
	var claims = new[]
	{
		new Claim("subscriptionId", subscriptionId.ToString())
	};

	var token = new JwtSecurityToken(
		claims: claims,
		expires: DateTime.UtcNow.AddHours(1),
		signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256)
	);

	return new JwtSecurityTokenHandler().WriteToken(token);
}

// --- Run App ---
app.UseAuthentication();
app.UseAuthorization();

//TODO: remove when deploying
app.Run();