using CmsApiLambda.DataContracts.DTOs.Models;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CmsApiLambda.IntegrationTests;

[TestFixture]
public class SitesEndpointsTests
{
	private WebAppFactory _factory = null!;
	private HttpClient _client = null!;

	[SetUp]
	public async Task Setup()
	{
		_factory = new WebAppFactory();
		_client = _factory.CreateClient();
		await TestHelpers.RegisterAndLoginAsync(_client, _factory.Faker);
	}

	[TearDown]
	public void Teardown()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	[Test]
	public async Task SitesCrud_ValidRequests_ShouldExecuteWithoutErrors()
	{
		var createRes = await _client.PostAsJsonAsync("/sites", new SiteDto
		{
			Name = "My Site",
			Domain = "example.com",
			Status = "draft"
		});
		createRes.StatusCode.Should().Be(HttpStatusCode.OK);
		var created = await createRes.Content.ReadFromJsonAsync<SiteDto>();
		created!.Id.Should().NotBe(Guid.Empty);

		var listRes = await _client.GetAsync("/sites");
		listRes.StatusCode.Should().Be(HttpStatusCode.OK);
		var list = await listRes.Content.ReadFromJsonAsync<List<SiteDto>>();
		list!.Should().Contain(s => s.Id == created.Id);

		var getRes = await _client.GetAsync($"/sites/{created.Id}");
		getRes.StatusCode.Should().Be(HttpStatusCode.OK);

		created.Status = "published";
		var putRes = await _client.PutAsJsonAsync($"/sites/{created.Id}", created);
		putRes.StatusCode.Should().Be(HttpStatusCode.OK);

		var delRes = await _client.DeleteAsync($"/sites/{created.Id}");
		delRes.StatusCode.Should().Be(HttpStatusCode.NoContent);
	}
}
