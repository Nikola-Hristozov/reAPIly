using CmsApiLambda.Application.Services;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentAssertions;

namespace CmsApiLambda.Tests;

[TestFixture]
public class ItemServiceTests : TestBase
{
	[Test]
	public async Task Create_List_Get_Update_Delete_GoodPath()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);
		var mapper = NewMapper();
		var svc = new ItemService(db, mapper);

		var subId = System.Guid.NewGuid();
		// The DbContext applies a global query filter on SubscriptionId (multi-tenant
		// isolation), which in production is set by middleware from the caller's JWT.
		// Tests must set it explicitly so queries aren't filtered down to nothing.
		db.CurrentSubscriptionId = subId;
		var site = new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = subId, Name = "S", Domain = "s.com", Status = "draft" };
		var page = new PageEntity { Id = System.Guid.NewGuid(), SiteId = site.Id, SubscriptionId = subId, Title = "P", Slug = "p", PageType = "information", Status = "draft", SortOrder = 0, Content = "" };
		var comp = new ComponentEntity { Id = System.Guid.NewGuid(), PageId = page.Id, SubscriptionId = subId, Name = "C", ComponentType = "richText", SortOrder = 0, Description = "" };
		db.Sites.Add(site); db.Pages.Add(page); db.Components.Add(comp);
		await db.SaveChangesAsync();

		var created = await svc.CreateAsync(subId, new CreateItemRequest
		{
			ComponentId = comp.Id,
			Name = "Item 1",
			Price = 9.99m,
			ImageUrl = null,
			Content = "Text",
			Metadata = "meta"
		});

		var list = await svc.ListByComponentAsync(subId, comp.Id);
		list.Should().ContainSingle(i => i.Id == created.Id);

		var fetched = await svc.GetAsync(subId, created.Id);
		fetched.Should().NotBeNull();

		var upd = await svc.UpdateAsync(subId, created.Id, new EditItemRequest
		{
			Id = created.Id,
			ComponentId = comp.Id,
			Name = "Item 1 Updated",
			Price = 19.99m,
			ImageUrl = null,
			Content = "Updated",
			Metadata = "meta2"
		});
		upd!.Name.Should().Be("Item 1 Updated");

		var ok = await svc.DeleteAsync(subId, created.Id);
		ok.Should().BeTrue();
	}
}
