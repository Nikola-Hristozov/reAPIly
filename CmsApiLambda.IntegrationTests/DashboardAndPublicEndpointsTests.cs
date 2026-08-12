using CmsApiLambda.DataContracts.DTOs.Models;
using FluentAssertions;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CmsApiLambda.IntegrationTests;

[TestFixture]
public class DashboardAndPublicEndpointsTests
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
	public async Task Dashboard_Should_Return_Metrics()
	{
		var res = await _client.GetAsync("/dashboard");
		res.StatusCode.Should().Be(HttpStatusCode.OK);
	}

	[Test]
	public async Task Public_Read_Should_Require_ApiKey_And_Return_Published_Content()
	{
		var siteRes = await _client.PostAsJsonAsync("/sites", new SiteDto
		{
			Name = "Public Site",
			Domain = "public.com",
			Status = "published"
		});
		var site = await siteRes.Content.ReadFromJsonAsync<SiteDto>();

		var pageRes = await _client.PostAsJsonAsync("/pages", new PageDto
		{
			SiteId = site!.Id,
			Title = "About",
			Slug = "about",
			PageType = "information",
			Status = "published",
			SortOrder = 0,
			Content = ""
		});
		var page = await pageRes.Content.ReadFromJsonAsync<PageDto>();

		var noKey = await _client.GetAsync($"/public/sites/{site.Id}");
		noKey.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

		var apiKey = await TestHelpers.IssueApiKeyAsync(_client);
		var client2 = _factory.CreateClient();
		client2.UseApiKey(apiKey);

		var pubSite = await client2.GetAsync($"/public/sites/{site.Id}");
		pubSite.StatusCode.Should().Be(HttpStatusCode.OK);
		var siteDto = await pubSite.Content.ReadFromJsonAsync<SiteDto>();
		siteDto!.Pages.Should().NotBeNullOrEmpty();

		var bySlug = await client2.GetAsync($"/public/sites/{site.Id}/pages/by-slug/{page!.Slug}");
		bySlug.StatusCode.Should().Be(HttpStatusCode.OK);
		var pageDto = await bySlug.Content.ReadFromJsonAsync<PageDto>();
		pageDto!.Slug.Should().Be(page.Slug);
	}
}
