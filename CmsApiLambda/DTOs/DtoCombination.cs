namespace CmsApiLambda.DTOs.Copy;
public class AuthResultDto
{
	public string Token { get; set; } = null!;
	public DateTime Expiration { get; set; }
	public Guid SubscriptionId { get; set; }
}

public class ComponentDto
{
	public Guid Id { get; set; }
	public Guid SiteId { get; set; }
	public Guid? ParentComponentId { get; set; }
	public string Name { get; set; }
	public string ComponentType { get; set; }
	public string Description { get; set; }
	public int SortOrder { get; set; }
}
public class FeatureDto
{
	public Guid Id { get; set; }
	public Guid SubscriptionTypeId { get; set; }
	public string Name { get; set; } = null!;
	public string Description { get; set; } = null!;
	public DateTime CreatedAt { get; set; }
}
public class ItemDto
{
	public Guid Id { get; set; }
	public Guid ComponentId { get; set; }
	public string Name { get; set; } = null!;
	public string? Description { get; set; }
	public decimal Price { get; set; }
	public string? ImageUrl { get; set; }
	public string? Content { get; set; }
	public string? Metadata { get; set; }
	public DateTime UpdatedAt { get; set; }
	public DateTime CreatedAt { get; set; }
}
public class LoginDto
{
	public string CustomerEmail { get; set; } = null!;
	public string Password { get; set; } = null!;
}
public class PageDto
{
	public Guid Id { get; set; }
	public Guid SiteId { get; set; }
	public Guid? ParentPageId { get; set; }
	public string PageType { get; set; } = "text";
	public string Title { get; set; } = null!;
	public string Slug { get; set; } = null!;
	public string Content { get; set; } = null!;
	public int SortOrder { get; set; } = 0;
	public string Status { get; set; } = "draft";
	public int Version { get; set; } = 1;
	public DateTime? PublishedAt { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }

	public List<PageDto> ChildPages { get; set; } = new();
}
public class RegisterDto
{
	public string CustomerName { get; set; } = null!;
	public string CustomerEmail { get; set; } = null!;
	public string Password { get; set; } = null!;
	public Guid SubscriptionTypeId { get; set; }
}
public class SiteDto
{
	public Guid Id { get; set; }
	public Guid SubscriptionId { get; set; }
	public string Name { get; set; } = null!;
	public string Domain { get; set; } = null!;
	public string Status { get; set; } = "draft";
	public int Version { get; set; } = 1;
	public DateTime? PublishedAt { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }

	public List<PageDto> Pages { get; set; } = new();
	public List<ComponentDto> Components { get; set; } = new();
}
public class SubscriptionDto
{
	public Guid Id { get; set; }
	public string CustomerName { get; set; } = null!;
	public string CustomerEmail { get; set; } = null!;
	public string PasswordHash { get; set; } = null!;
	public Guid SubscriptionTypeId { get; set; }
	public DateTime SubscriptionEndDate { get; set; }
	public DateTime CreatedAt { get; set; }

	public List<SiteDto> Sites { get; set; } = new();
}
public class SubscriptionTypeDto
{
	public Guid Id { get; set; }
	public string Name { get; set; } = null!;
	public decimal Price { get; set; }
	public DateTime CreatedAt { get; set; }

	public List<SubscriptionDto> Subscriptions { get; set; } = new();
	public List<FeatureDto> Features { get; set; } = new();
}
