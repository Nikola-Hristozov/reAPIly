namespace CmsApiLambda.DTOs;

public class RegisterDto
{
	public string CustomerName { get; set; } = null!;
	public string CustomerEmail { get; set; } = null!;
	public string Password { get; set; } = null!;
	public Guid SubscriptionTypeId { get; set; }
}
