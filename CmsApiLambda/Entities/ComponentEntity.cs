namespace CmsApiLambda.Entities;

public class ComponentEntity
{
	public Guid Id { get; set; }
	public Guid SiteId { get; set; }
	public Guid? ParentComponentId { get; set; } // optional for hierarchy
	public string Name { get; set; }
	public string ComponentType { get; set; } // e.g., "blog", "product"
	public string Description { get; set; }
	public int SortOrder { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }

	// Navigation properties
	public SiteEntity Site { get; set; }
	public ICollection<ItemEntity> Items { get; set; }
	public ComponentEntity ParentComponent { get; set; }
	public ICollection<ComponentEntity> ChildComponents { get; set; }
}