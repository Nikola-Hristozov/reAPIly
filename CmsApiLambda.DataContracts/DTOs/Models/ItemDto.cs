namespace CmsApiLambda.DataContracts.DTOs.Models;

public class ItemDto
{
	public Guid Id { get; set; }
	public Guid ComponentId { get; set; }
	public string Name { get; set; } = null!;
	public string? Description { get; set; }
	public decimal Price { get; set; }
	public string? ImageUrl { get; set; }
	public string? Content { get; set; }
	public string? Metadata { get; set; }
	public DateTime UpdatedAt { get; set; }
	public DateTime CreatedAt { get; set; }
}
