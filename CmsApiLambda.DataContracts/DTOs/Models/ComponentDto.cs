namespace CmsApiLambda.DataContracts.DTOs.Models;

public class ComponentDto
{
	public Guid Id { get; set; }
	public Guid PageId { get; set; }
	public Guid? ParentComponentId { get; set; }
	public string Name { get; set; }
	public string ComponentType { get; set; }
	public string Description { get; set; }
	public int SortOrder { get; set; }

	public List<ComponentDto>? ChildComponents { get; set; } = new();
	public List<ItemDto>? Items { get; set; } = new();

}