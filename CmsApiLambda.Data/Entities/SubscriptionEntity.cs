namespace CmsApiLambda.Data.Entities;

public class SubscriptionEntity
{
	public Guid Id { get; set; }
	public string CustomerName { get; set; } = null!;
	public string CustomerEmail { get; set; } = null!;
	public string PasswordHash { get; set; } = null!;
	public Guid? ApiKeyId { get; set; }
	public string? ApiKeyHash { get; set; }
	public string? ApiKeyLast4 { get; set; }
	public DateTime? ApiKeyCreatedAt { get; set; }

	public Guid? SubscriptionTypeId { get; set; }
	public DateTime SubscriptionEndDate { get; set; }
	public DateTime CreatedAt { get; set; }
	public SubscriptionTypeEntity? SubscriptionType { get; set; }
	public ICollection<SiteEntity> Sites { get; set; } = new List<SiteEntity>();
}
