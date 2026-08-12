using CmsApiLambda.Application.Services;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentAssertions;

namespace CmsApiLambda.Tests;

[TestFixture]
public class PageServiceTests : TestBase
{
	[Test]
	public async Task Create_List_GetTree_GoodPath()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);
		var mapper = NewMapper();
		var svc = new PageService(db, mapper);

		var subId = System.Guid.NewGuid();
		// The DbContext applies a global query filter on SubscriptionId (multi-tenant
		// isolation), which in production is set by middleware from the caller's JWT.
		// Tests must set it explicitly so queries aren't filtered down to nothing.
		db.CurrentSubscriptionId = subId;
		var site = new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = subId, Name = "S", Domain = "s.com", Status = "draft" };
		db.Sites.Add(site);
		await db.SaveChangesAsync();

		var page = await svc.CreateAsync(subId, new CreatePageRequest
		{
			SiteId = site.Id,
			Title = "Home",
			Slug = "home",
			PageType = "information",
			Status = "draft",
			SortOrder = 0,
			Content = ""
		});

		page.Id.Should().NotBeEmpty();

		var compTop = new ComponentEntity
		{
			Id = System.Guid.NewGuid(),
			PageId = page.Id,
			SubscriptionId = subId,
			Name = "Hero",
			ComponentType = "hero",
			SortOrder = 0,
			Description = ""
		};
		var compChild = new ComponentEntity
		{
			Id = System.Guid.NewGuid(),
			PageId = page.Id,
			SubscriptionId = subId,
			Name = "CTA",
			ComponentType = "richText",
			SortOrder = 1,
			ParentComponentId = compTop.Id,
			Description = ""
		};
		var itemTop = new ItemEntity
		{
			Id = System.Guid.NewGuid(),
			ComponentId = compTop.Id,
			SubscriptionId = subId,
			Name = "Welcome",
			Price = 0
		};
		db.Components.AddRange(compTop, compChild);
		db.Items.Add(itemTop);
		await db.SaveChangesAsync();

		var list = await svc.ListBySiteAsync(subId, site.Id);
		list.Should().ContainSingle(p => p.Id == page.Id);

		var tree = await svc.GetTreeAsync(subId, page.Id);
		tree.Should().NotBeNull();
		tree!.Components.Should().HaveCount(1);
		tree.Components![0].ChildComponents.Should().HaveCount(1);
	}

	[Test]
	public async Task Update_Delete_Page_GoodPath()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);
		var mapper = NewMapper();
		var svc = new PageService(db, mapper);

		var subId = System.Guid.NewGuid();
		// The DbContext applies a global query filter on SubscriptionId (multi-tenant
		// isolation), which in production is set by middleware from the caller's JWT.
		// Tests must set it explicitly so queries aren't filtered down to nothing.
		db.CurrentSubscriptionId = subId;
		var site = new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = subId, Name = "S", Domain = "s.com", Status = "draft" };
		db.Sites.Add(site);
		await db.SaveChangesAsync();

		var p = await svc.CreateAsync(subId, new CreatePageRequest
		{
			SiteId = site.Id,
			Title = "About",
			Slug = "about",
			PageType = "information",
			Status = "draft",
			SortOrder = 1,
			Content = ""
		});

		var upd = await svc.UpdateAsync(subId, p.Id, new EditPageRequest
		{
			Id = p.Id,
			SiteId = site.Id,
			Title = "About us",
			Slug = "about-us",
			PageType = "information",
			Status = "published",
			SortOrder = 1,
			Content = ""
		});

		upd.Should().NotBeNull();
		upd!.Status.Should().Be("published");

		var ok = await svc.DeleteAsync(subId, p.Id);
		ok.Should().BeTrue();
	}
}
