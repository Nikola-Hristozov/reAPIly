namespace CmsApiLambda.Data.Entities;

public class SubscriptionTypeEntity
{
	public Guid Id { get; set; }
	public string Name { get; set; } = null!;
	public decimal Price { get; set; }
	public DateTime CreatedAt { get; set; }

	public ICollection<SubscriptionEntity> Subscriptions { get; set; } = new List<SubscriptionEntity>();
	public ICollection<FeatureEntity> Features { get; set; } = new List<FeatureEntity>();
}
