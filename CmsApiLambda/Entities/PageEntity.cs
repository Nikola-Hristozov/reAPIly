namespace CmsApiLambda.Entities;

public class PageEntity
{
	public Guid Id { get; set; }
	public Guid SiteId { get; set; }
	public Guid? ParentPageId { get; set; }
	public string PageType { get; set; } = "text"; // landing / text / list
	public string Title { get; set; } = null!;
	public string Slug { get; set; } = null!;
	public string Content { get; set; } = null!;
	public int SortOrder { get; set; } = 0;
	public string Status { get; set; } = "draft";
	public int Version { get; set; } = 1;
	public DateTime? PublishedAt { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }

	// Navigation
	public SiteEntity Site { get; set; } = null!;
	public PageEntity? ParentPage { get; set; }
	public ICollection<PageEntity> ChildPages { get; set; } = new List<PageEntity>();
}
