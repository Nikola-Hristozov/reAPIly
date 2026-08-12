using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.DataContracts.DTOs.Responses;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Application.Services;

public class DashboardService : IDashboardService
{
	private readonly CmsDbContext _db;
	public DashboardService(CmsDbContext db) => _db = db;

	public async Task<DashboardMetricsResponse> GetMetricsAsync(Guid subId)
	{
		var sites = await _db.Sites.AsNoTracking()
			.Where(s => s.SubscriptionId == subId)
			.Include(s => s.Pages)
			.AsSplitQuery()
			.ToListAsync();

		return new DashboardMetricsResponse()
		{
			FullyPublished = sites.Count(s => s.Status == "published" && s.Pages.All(p => p.Status == "published")),
			DraftSites = sites.Count(s => s.Status == "draft"),
			PublishedWithDraftPages = sites.Count(s => s.Status == "published" && s.Pages.Any(p => p.Status == "draft")),
			ArchivedSites = sites.Count(s => s.Status == "archived")
		};
	}
}
