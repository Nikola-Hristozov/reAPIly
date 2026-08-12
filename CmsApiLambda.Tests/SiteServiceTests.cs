using CmsApiLambda.Application.Services;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Requests;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Tests;

[TestFixture]
public class SiteServiceTests : TestBase
{
	[Test]
	public async Task ListAsync_ShouldReturnOnlySubscriberSites()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);
		var mapper = NewMapper();

		var subA = System.Guid.NewGuid();
		var subB = System.Guid.NewGuid();
		// The DbContext applies a global query filter on SubscriptionId (multi-tenant
		// isolation), which in production is set by middleware from the caller's JWT.
		// Tests must set it explicitly so queries aren't filtered down to nothing.
		db.CurrentSubscriptionId = subA;

		db.Sites.AddRange(
			new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = subA, Name = "A1", Domain = "a1.com", Status = "draft" },
			new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = subA, Name = "A2", Domain = "a2.com", Status = "published" },
			new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = subB, Name = "B1", Domain = "b1.com", Status = "draft" }
		);
		await db.SaveChangesAsync();

		var svc = new SiteService(db, mapper);
		var list = await svc.ListAsync(subA);

		list.Should().HaveCount(2);
		list.Select(s => s.Name).Should().OnlyContain(n => n.StartsWith("A"));
	}

	[Test]
	public async Task Create_Update_Delete_Site_GoodPath()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);
		var mapper = NewMapper();
		var svc = new SiteService(db, mapper);

		var subId = System.Guid.NewGuid();
		db.CurrentSubscriptionId = subId;

		var created = await svc.CreateAsync(subId, new CreateSiteRequest
		{
			Name = "My Site",
			Domain = "example.com",
			Status = "draft"
		});

		created.Id.Should().NotBeEmpty();
		created.Name.Should().Be("My Site");

		var updated = await svc.UpdateAsync(subId, created.Id, new EditSiteRequest
		{
			Id = created.Id,
			Name = "Renamed",
			Domain = "example.com",
			Status = "published",
			SubscriptionId = subId
		});
		updated.Should().NotBeNull();
		updated!.Name.Should().Be("Renamed");
		updated.Status.Should().Be("published");

		var ok = await svc.DeleteAsync(subId, created.Id);
		ok.Should().BeTrue();

		var exists = await db.Sites.AnyAsync(s => s.Id == created.Id);
		exists.Should().BeFalse();
	}
}
