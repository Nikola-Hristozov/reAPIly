using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CmsApiLambda.Application.Services;

public class AuthService : IAuthService
{
	private readonly JwtOptions _jwt;
	private readonly CmsDbContext _db;
	public AuthService(IOptions<JwtOptions> jwt, CmsDbContext db) { _jwt = jwt.Value; _db = db; }

	public async Task<Result<AuthenticationResponse, string>> RegisterAsync(RegisterRequest dto)
	{
		if (await _db.Subscriptions.AnyAsync(s => s.CustomerEmail == dto.CustomerEmail))
			return Result<AuthenticationResponse, string>.FromErr("Email already registered.");

		var subType = await _db.SubscriptionTypes.FirstOrDefaultAsync(x => x.Id == dto.SubscriptionTypeId);
		var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

		var sub = new SubscriptionEntity
		{
			Id = Guid.NewGuid(),
			CustomerName = dto.CustomerName,
			CustomerEmail = dto.CustomerEmail,
			PasswordHash = passwordHash,
			SubscriptionType = subType,
			SubscriptionEndDate = DateTime.UtcNow.AddYears(1),
			CreatedAt = DateTime.UtcNow
		};
		_db.Subscriptions.Add(sub);
		await _db.SaveChangesAsync();

		var token = GenerateJwt(sub.Id, _jwt.Secret); 
		return Result<AuthenticationResponse, string>.FromOk(new AuthenticationResponse
		{
			Token = token,
			Expiration = DateTime.UtcNow.AddHours(1),
			SubscriptionId = sub.Id
		});
	}

	public async Task<Result<AuthenticationResponse, string>> LoginAsync(LoginRequest dto)
	{
		var sub = await _db.Subscriptions.FirstOrDefaultAsync(s => s.CustomerEmail == dto.CustomerEmail);
		if (sub is null) return Result<AuthenticationResponse, string>.FromErr("Invalid credentials.");

		if (!BCrypt.Net.BCrypt.Verify(dto.Password, sub.PasswordHash)) return Result<AuthenticationResponse, string>.FromErr("Invalid credentials.");

		var token = GenerateJwt(sub.Id, _jwt.Secret);
		return Result<AuthenticationResponse, string>.FromOk(new AuthenticationResponse
		{
			Token = token,
			Expiration = DateTime.UtcNow.AddHours(1),
			SubscriptionId = sub.Id
		});
	}

	static string GenerateJwt(Guid subscriptionId, string key)
	{
		var claims = new[] { new Claim("subscriptionId", subscriptionId.ToString()) };
		var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
		var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(1), signingCredentials: creds);
		return new JwtSecurityTokenHandler().WriteToken(token);
	}
}
