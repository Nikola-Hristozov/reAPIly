namespace CmsApiLambda.DTOs;

public class SiteDto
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

	public List<PageDto> Pages { get; set; } = new();
	public List<ComponentDto> Components { get; set; } = new();
}
