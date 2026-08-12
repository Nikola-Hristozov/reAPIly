using CmsApiLambda.Application.Services;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Tests;

[TestFixture]
public class AuthServiceTests : TestBase
{
	[Test]
	public async Task RegisterAsync_Should_Create_Subscription_And_Return_Token()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);

		var free = new SubscriptionTypeEntity { Id = System.Guid.NewGuid(), Name = "Free", Price = 0m };
		db.SubscriptionTypes.Add(free);
		await db.SaveChangesAsync();

		var svc = new AuthService(Jwt(), db);

		var dto = new RegisterRequest
		{
			CustomerName = Faker().Person.FullName,
			CustomerEmail = Faker().Internet.Email(),
			Password = "P@ssw0rd!",
			SubscriptionTypeId = free.Id
		};

		var result = await svc.RegisterAsync(dto);
		result.Ok.Should().NotBeNull();
		result.Err.Should().BeNull();

		var token = result.Ok!.Token;
		token.Should().NotBeNullOrWhiteSpace();

		var sub = await db.Subscriptions.FirstOrDefaultAsync(s => s.CustomerEmail == dto.CustomerEmail);
		sub.Should().NotBeNull();
		BCrypt.Net.BCrypt.Verify(dto.Password, sub!.PasswordHash).Should().BeTrue();
	}

	[Test]
	public async Task LoginAsync_Should_Return_Token_For_Valid_Credentials()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);

		var password = "P@ssw0rd!";
		var sub = new SubscriptionEntity
		{
			Id = System.Guid.NewGuid(),
			CustomerName = "Tester",
			CustomerEmail = "tester@example.com",
			PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
		};
		db.Subscriptions.Add(sub);
		await db.SaveChangesAsync();

		var svc = new AuthService(Jwt(), db);

		var result = await svc.LoginAsync(new LoginRequest { CustomerEmail = sub.CustomerEmail, Password = password });
		result.Ok.Should().NotBeNull();
		result.Ok!.Token.Should().NotBeNullOrWhiteSpace();
	}
}
