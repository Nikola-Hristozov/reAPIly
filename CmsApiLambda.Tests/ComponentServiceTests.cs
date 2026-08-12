using CmsApiLambda.Application.Services;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Linq.Expressions;

namespace CmsApiLambda.Tests;

[TestFixture]
public class ComponentServiceTests : TestBase
{
		[Test]
	public async Task Create_List_GetWithChildren_Update_Delete_GoodPath()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);
		var mapper = NewMapper();
		var svc = new ComponentService(db, mapper);

		var subId = System.Guid.NewGuid();
		// The DbContext applies a global query filter on SubscriptionId (multi-tenant
		// isolation), which in production is set by middleware from the caller's JWT.
		// Tests must set it explicitly so queries aren't filtered down to nothing.
		db.CurrentSubscriptionId = subId;
		var site = new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = subId, Name = "S", Domain = "s.com", Status = "draft" };
		var page = new PageEntity { Id = System.Guid.NewGuid(), SiteId = site.Id, SubscriptionId = subId, Title = "P", Slug = "p", PageType = "information", Status = "draft", SortOrder = 0, Content = "" };
		db.Sites.Add(site);
		db.Pages.Add(page);
		await db.SaveChangesAsync();

		var created = await svc.CreateAsync(subId, new CreateComponentRequest
		{
			PageId = page.Id,
			Name = "Hero",
			ComponentType = "hero",
			SortOrder = 0,
			Description = ""
		});
		created.Id.Should().NotBeEmpty();

		var child = new ComponentEntity
		{
			Id = System.Guid.NewGuid(),
			PageId = page.Id,
			SubscriptionId = subId,
			Name = "CTA",
			ComponentType = "richText",
			SortOrder = 1,
			ParentComponentId = created.Id,
			Description = ""
		};
		var itm = new ItemEntity
		{
			Id = System.Guid.NewGuid(),
			SubscriptionId = subId,
			ComponentId = created.Id,
			Name = "Welcome"
		};
		db.Components.Add(child);
		db.Items.Add(itm);
		await db.SaveChangesAsync();

		var list = await svc.ListByPageAsync(subId, page.Id);
		list.Should().ContainSingle(c => c.Id == created.Id);

		var withChildren = await svc.GetWithChildrenAsync(subId, created.Id);
		withChildren.Should().NotBeNull();
		withChildren!.Items.Should().HaveCount(1);
		withChildren.ChildComponents.Should().HaveCount(1);

		var updated = await svc.UpdateAsync(subId, created.Id, new EditComponentRequest
		{
			Id = created.Id,
			PageId = page.Id,
			Name = "Renamed",
			ComponentType = "hero",
			SortOrder = 2
		});
		updated!.Name.Should().Be("Renamed");

		var ok = await svc.DeleteAsync(subId, created.Id);
		ok.Should().BeTrue();
	}
}
