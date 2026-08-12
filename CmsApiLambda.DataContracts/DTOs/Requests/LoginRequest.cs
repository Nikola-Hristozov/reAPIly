namespace CmsApiLambda.DataContracts.DTOs.Requests;

public class LoginRequest
{
    public string CustomerEmail { get; set; } = null!;
    public string Password { get; set; } = null!;
}
