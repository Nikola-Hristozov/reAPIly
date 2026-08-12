namespace CmsApiLambda.Data.Entities;

public class ItemEntity
{
	public Guid Id { get; set; }
	public Guid ComponentId { get; set; }
	public Guid? SubscriptionId { get; set; }
	public string Name { get; set; } = null!;
	public string? Description { get; set; }
	public decimal Price { get; set; }
	public string? ImageUrl { get; set; }
	public string? Content { get; set; }
	public string? Metadata { get; set; }
	public DateTime UpdatedAt { get; set; }
	public DateTime CreatedAt { get; set; }

	public ComponentEntity Component { get; set; } = null!;
	public SubscriptionEntity? Subscription { get; set; } = null!;
}