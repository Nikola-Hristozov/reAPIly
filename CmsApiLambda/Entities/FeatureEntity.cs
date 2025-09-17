namespace CmsApiLambda.Entities;

public class FeatureEntity
{
	public Guid Id { get; set; }
	public Guid SubscriptionTypeId { get; set; }
	public string Name { get; set; } = null!;
	public string Description { get; set; } = null!;
	public DateTime CreatedAt { get; set; }

	// Navigation
	public SubscriptionTypeEntity SubscriptionType { get; set; } = null!;
}
