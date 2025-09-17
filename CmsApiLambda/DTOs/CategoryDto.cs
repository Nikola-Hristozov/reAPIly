namespace CmsApiLambda.DTOs;

public class ComponentDto
{
    public Guid Id { get; set; }
    public Guid SiteId { get; set; }
    public Guid? ParentComponentId { get; set; }
    public string Name { get; set; }
    public string ComponentType { get; set; }
    public string Description { get; set; }
    public int SortOrder { get; set; }
}