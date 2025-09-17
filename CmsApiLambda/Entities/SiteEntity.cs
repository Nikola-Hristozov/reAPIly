namespace CmsApiLambda.Entities;

public class SiteEntity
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

	// Navigation
	public SubscriptionEntity Subscription { get; set; } = null!;
	public ICollection<PageEntity> Pages { get; set; } = new List<PageEntity>();
	public ICollection<ComponentEntity> Components { get; set; } = new List<ComponentEntity>();
}
