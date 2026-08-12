namespace CmsApiLambda.DataContracts.DTOs.Responses;

public class AuthenticationResponse
{
    public string Token { get; set; } = null!;
    public DateTime Expiration { get; set; }
    public Guid SubscriptionId { get; set; }
}