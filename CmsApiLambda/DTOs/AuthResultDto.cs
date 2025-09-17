namespace CmsApiLambda.DTOs;

public class AuthResultDto
{
	public string Token { get; set; } = null!;
	public DateTime Expiration { get; set; }
	public Guid SubscriptionId { get; set; }
}