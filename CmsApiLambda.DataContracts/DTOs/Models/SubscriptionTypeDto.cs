namespace CmsApiLambda.DataContracts.DTOs.Models;

public class SubscriptionTypeDto
{
	public Guid Id { get; set; }
	public string Name { get; set; } = null!;
	public decimal Price { get; set; }
	public DateTime CreatedAt { get; set; }

	public List<SubscriptionDto> Subscriptions { get; set; } = new();
	public List<FeatureDto> Features { get; set; } = new();
}
