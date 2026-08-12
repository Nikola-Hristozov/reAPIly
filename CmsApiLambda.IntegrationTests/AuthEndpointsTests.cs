using Bogus;
using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;
using FluentAssertions;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CmsApiLambda.IntegrationTests;

[TestFixture]
public class AuthEndpointsTests
{
	private WebAppFactory _factory = null!;
	private HttpClient _client = null!;

	[SetUp]
	public void Setup()
	{
		_factory = new WebAppFactory();
		_client = _factory.CreateClient();
	}

	[TearDown]
	public void Teardown()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	[Test]
	public async Task Register_Then_Login_Should_Succeed()
	{
		var faker = new Faker();
		var email = faker.Internet.Email();
		var pass = "P@ssw0rd!";

		var reg = new RegisterRequest
		{
			CustomerName = faker.Person.FullName,
			CustomerEmail = email,
			Password = pass,
			SubscriptionTypeId = WebAppFactory.SeedPlanId
		};

		var regRes = await _client.PostAsJsonAsync("/auth/register", reg);
		regRes.StatusCode.Should().Be(HttpStatusCode.OK);

		var loginRes = await _client.PostAsJsonAsync("/auth/login", new LoginRequest
		{
			CustomerEmail = email,
			Password = pass
		});

		loginRes.StatusCode.Should().Be(HttpStatusCode.OK);
		var auth = await loginRes.Content.ReadFromJsonAsync<AuthenticationResponse>();
		auth!.Token.Should().NotBeNullOrWhiteSpace();
	}

	[Test]
	public async Task Issue_Revoke_ApiKey_Should_Work()
	{
		var (auth, _) = await TestHelpers.RegisterAndLoginAsync(_client, _factory.Faker);

		var issue = await _client.PostAsync("/auth/api-keys/issue", null);
		issue.StatusCode.Should().Be(HttpStatusCode.OK);

		var list = await _client.GetAsync("/auth/api-keys");
		list.StatusCode.Should().Be(HttpStatusCode.OK);

		var revoke = await _client.PostAsync("/auth/api-keys/revoke", null);
		revoke.StatusCode.Should().Be(HttpStatusCode.NoContent);
	}
}
