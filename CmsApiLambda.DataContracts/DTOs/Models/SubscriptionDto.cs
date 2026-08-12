namespace CmsApiLambda.DataContracts.DTOs.Models;

public class SubscriptionDto
{
	public Guid Id { get; set; }
	public string CustomerName { get; set; } = null!;
	public string CustomerEmail { get; set; } = null!;
	public string PasswordHash { get; set; } = null!;
	public Guid SubscriptionTypeId { get; set; }
	public DateTime SubscriptionEndDate { get; set; }
	public DateTime CreatedAt { get; set; }

	public List<SiteDto> Sites { get; set; } = new();
}
