using Bogus;
using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;
using FluentAssertions;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace CmsApiLambda.IntegrationTests;

public static class TestHelpers
{
	public static async Task<(AuthenticationResponse auth, Guid subscriptionId)> RegisterAndLoginAsync(
		HttpClient client, Faker faker)
	{
		var email = faker.Internet.Email();
		var pass = "P@ssw0rd!";

		var reg = new RegisterRequest
		{
			CustomerName = faker.Person.FullName,
			CustomerEmail = email,
			Password = pass,
			SubscriptionTypeId = WebAppFactory.SeedPlanId
		};
		var regRes = await client.PostAsJsonAsync("/auth/register", reg);
		regRes.EnsureSuccessStatusCode();
		var regAuth = await regRes.Content.ReadFromJsonAsync<AuthenticationResponse>();
		regAuth.Should().NotBeNull();

		var loginRes = await client.PostAsJsonAsync("/auth/login", new LoginRequest
		{
			CustomerEmail = email,
			Password = pass
		});
		loginRes.EnsureSuccessStatusCode();
		var auth = await loginRes.Content.ReadFromJsonAsync<AuthenticationResponse>();
		auth.Should().NotBeNull();

		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

		var subId = auth.SubscriptionId != Guid.Empty ? auth.SubscriptionId : Guid.Empty;
		return (auth!, subId);
	}

	public static async Task<string> IssueApiKeyAsync(HttpClient client)
	{
		var res = await client.PostAsync("/auth/api-keys/issue", content: null);
		res.EnsureSuccessStatusCode();
		using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
		return doc.RootElement.GetProperty("apiKey").GetString()!;
	}

	public static void UseApiKey(this HttpClient client, string apiKey)
	{
		client.DefaultRequestHeaders.Remove("X-Api-Key");
		client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
	}
}
