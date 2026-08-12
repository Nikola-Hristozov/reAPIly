using CmsApiLambda.Application.Services;
using CmsApiLambda.Data.Entities;
using FluentAssertions;

namespace CmsApiLambda.Tests;

[TestFixture]
public class DashboardServiceTests : TestBase
{
	[Test]
	public async Task GetMetricsAsync_Should_Count_Statuses_Correctly()
	{
		var opts = NewDbOptions();
		await using var db = NewDbContext(opts);

		var sub = System.Guid.NewGuid();
		// The DbContext applies a global query filter on SubscriptionId (multi-tenant
		// isolation), which in production is set by middleware from the caller's JWT.
		// Tests must set it explicitly so queries aren't filtered down to nothing.
		db.CurrentSubscriptionId = sub;

		var s1 = new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = sub, Name = "S1", Domain = "s1.com", Status = "published" };
		var s1p1 = new PageEntity { Id = System.Guid.NewGuid(), SubscriptionId = sub, SiteId = s1.Id, Title = "P1", Slug = "p1", PageType = "information", Status = "published", SortOrder = 0, Content = "" };

		var s2 = new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = sub, Name = "S2", Domain = "s2.com", Status = "draft" };
		var s2p1 = new PageEntity { Id = System.Guid.NewGuid(), SubscriptionId = sub, SiteId = s2.Id, Title = "P1", Slug = "p1", PageType = "information", Status = "draft", SortOrder = 0, Content = "" };

		var s3 = new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = sub, Name = "S3", Domain = "s3.com", Status = "published" };
		var s3p1 = new PageEntity { Id = System.Guid.NewGuid(), SubscriptionId = sub, SiteId = s3.Id, Title = "P1", Slug = "p1", PageType = "information", Status = "draft", SortOrder = 0, Content = "" };

		var s4 = new SiteEntity { Id = System.Guid.NewGuid(), SubscriptionId = sub, Name = "S4", Domain = "s4.com", Status = "archived" };

		db.Sites.AddRange(s1, s2, s3, s4);
		db.Pages.AddRange(s1p1, s2p1, s3p1);
		await db.SaveChangesAsync();

		var svc = new DashboardService(db);
		var metrics = await svc.GetMetricsAsync(sub);

		(metrics.FullyPublished).Should().Be(1);
		(metrics.DraftSites).Should().Be(1);
		(metrics.PublishedWithDraftPages).Should().Be(1);
		(metrics.ArchivedSites).Should().Be(1);
	}
}
