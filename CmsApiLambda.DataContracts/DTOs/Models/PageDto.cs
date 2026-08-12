namespace CmsApiLambda.DataContracts.DTOs.Models;

public class PageDto
{
	public Guid Id { get; set; }
	public Guid SiteId { get; set; }
	public Guid? ParentPageId { get; set; }
	public string PageType { get; set; } = "text";
	public string Title { get; set; } = null!;
	public string Slug { get; set; } = null!;
	public string Content { get; set; } = null!;
	public int SortOrder { get; set; } = 0;
	public string Status { get; set; } = "draft";
	public int Version { get; set; } = 1;
	public DateTime? PublishedAt { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }

	public List<PageDto> ChildPages { get; set; } = new();
	public List<ComponentDto>? Components { get; set; } = new();
}
