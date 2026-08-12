namespace CmsApiLambda.DataContracts.DTOs.Models;

public class FeatureDto
{
	public Guid Id { get; set; }
	public Guid SubscriptionTypeId { get; set; }
	public string Name { get; set; } = null!;
	public string Description { get; set; } = null!;
	public DateTime CreatedAt { get; set; }
}
