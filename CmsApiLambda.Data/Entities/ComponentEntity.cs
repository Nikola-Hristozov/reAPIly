namespace CmsApiLambda.Data.Entities;

public class ComponentEntity
{
	public Guid Id { get; set; }
	public Guid? SubscriptionId { get; set; }
	public Guid PageId { get; set; }
	public Guid? ParentComponentId { get; set; }
	public string Name { get; set; }
	public string ComponentType { get; set; }
	public string Description { get; set; }
	public int SortOrder { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }

	public SubscriptionEntity? Subscription { get; set; } = null!;
	public PageEntity Page { get; set; }
	public ICollection<ItemEntity> Items { get; set; }
	public ComponentEntity ParentComponent { get; set; }
	public ICollection<ComponentEntity> ChildComponents { get; set; }
}