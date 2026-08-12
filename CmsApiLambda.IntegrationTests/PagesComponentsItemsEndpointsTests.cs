using CmsApiLambda.DataContracts.DTOs.Models;
using FluentAssertions;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CmsApiLambda.IntegrationTests;

[TestFixture]
public class PagesComponentsItemsEndpointsTests
{
	private WebAppFactory _factory = null!;
	private HttpClient _client = null!;

	private Guid _siteId;

	[SetUp]
	public async Task Setup()
	{
		_factory = new WebAppFactory();
		_client = _factory.CreateClient();
		await TestHelpers.RegisterAndLoginAsync(_client, _factory.Faker);

		var siteRes = await _client.PostAsJsonAsync("/sites", new SiteDto
		{
			Name = "Demo",
			Domain = "demo.com",
			Status = "published"
		});
		var site = await siteRes.Content.ReadFromJsonAsync<SiteDto>();
		_siteId = site!.Id;
	}

	[TearDown]
	public void Teardown()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	[Test]
	public async Task Pages_Components_Items_HappyPath()
	{
		var pageCreateRes = await _client.PostAsJsonAsync("/pages", new PageDto
		{
			SiteId = _siteId,
			Title = "Home",
			Slug = "home",
			PageType = "information",
			Status = "draft",
			SortOrder = 0,
			Content = ""
		});
		pageCreateRes.StatusCode.Should().Be(HttpStatusCode.OK);
		var page = await pageCreateRes.Content.ReadFromJsonAsync<PageDto>();
		page!.Id.Should().NotBe(Guid.Empty);

		page.Status = "published";
		var pagePut = await _client.PutAsJsonAsync($"/pages/{page.Id}", page);
		pagePut.StatusCode.Should().Be(HttpStatusCode.OK);

		var compCreate = await _client.PostAsJsonAsync("/components", new ComponentDto
		{
			PageId = page.Id,
			Name = "Hero",
			ComponentType = "hero",
			SortOrder = 0,
			Description = ""
		});
		compCreate.StatusCode.Should().Be(HttpStatusCode.OK);
		var comp = await compCreate.Content.ReadFromJsonAsync<ComponentDto>();

		var itemCreate = await _client.PostAsJsonAsync("/items", new ItemDto
		{
			ComponentId = comp!.Id,
			Name = "Welcome",
			Price = 0m,
			Content = "Hello",
			Metadata = "meta"
		});
		itemCreate.StatusCode.Should().Be(HttpStatusCode.OK);
		var item = await itemCreate.Content.ReadFromJsonAsync<ItemDto>();

		var pageGet = await _client.GetAsync($"/pages/{page.Id}");
		pageGet.StatusCode.Should().Be(HttpStatusCode.OK);
		var pageTree = await pageGet.Content.ReadFromJsonAsync<PageDto>();
		pageTree!.Components.Should().NotBeNullOrEmpty();

		var compGet = await _client.GetAsync($"/components/{comp.Id}");
		compGet.StatusCode.Should().Be(HttpStatusCode.OK);

		item!.Name = "Welcome Updated";
		var itemPut = await _client.PutAsJsonAsync($"/items/{item.Id}", item);
		itemPut.StatusCode.Should().Be(HttpStatusCode.OK);

		var itemDel = await _client.DeleteAsync($"/items/{item.Id}");
		itemDel.StatusCode.Should().Be(HttpStatusCode.NoContent);
	}
}
