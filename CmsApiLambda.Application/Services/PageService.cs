using AutoMapper;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Application.Services;

public class PageService : IPageService
{
	private readonly CmsDbContext _db;
	private readonly IMapper _mapper;
	public PageService(CmsDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

	public async Task<List<GetPageResponse>> ListBySiteAsync(Guid subId, Guid siteId)
	{
		var pages = await _db.Pages
			.AsNoTracking()
			.Where(p => p.SiteId == siteId && p.Site.SubscriptionId == subId)
			.OrderBy(p => p.SortOrder)
			.ToListAsync();

		return _mapper.Map<List<GetPageResponse>>(pages);
	}

	public async Task<GetPageResponse?> GetTreeAsync(Guid subId, Guid id)
	{
		var page = await _db.Pages
			.AsNoTracking()
			.Include(p => p.ParentPage)
			.Include(p => p.ChildPages)
			.Include(p => p.Components).ThenInclude(c => c.Items)
			.Include(p => p.Components).ThenInclude(c => c.ChildComponents).ThenInclude(cc => cc.Items)
			.Where(p => p.Id == id && p.Site.SubscriptionId == subId)
			.AsSplitQuery()
			.FirstOrDefaultAsync();

		if (page != null)
			page.Components = page.Components.Where(x => x.ParentComponentId == null).ToList();

		return page is null ? null : _mapper.Map<GetPageResponse>(page);
	}

	public async Task<CreatePageResponse> CreateAsync(Guid subId, CreatePageRequest dto)
	{
		var site = await _db.Sites.FirstOrDefaultAsync(s => s.Id == dto.SiteId && s.SubscriptionId == subId);
		if (site is null) throw new InvalidOperationException("Invalid site.");

		var page = _mapper.Map<PageEntity>(dto);
		page.Id = Guid.NewGuid();
		page.SubscriptionId = subId;
		page.CreatedAt = page.UpdatedAt = DateTime.UtcNow;

		_db.Pages.Add(page);
		await _db.SaveChangesAsync();
		return _mapper.Map<CreatePageResponse>(page);
	}

	public async Task<EditPageResponse> UpdateAsync(Guid subId, Guid id, EditPageRequest dto)
	{
		var page = await _db.Pages.Include(p => p.Site).FirstOrDefaultAsync(p => p.Id == id && p.Site.SubscriptionId == subId);
		if (page is null) return null;

		_mapper.Map(dto, page);
		page.UpdatedAt = DateTime.UtcNow;
		page.PublishedAt = page.Status == "published" ? page.PublishedAt ?? DateTime.UtcNow : null;

		await _db.SaveChangesAsync();
		return _mapper.Map<EditPageResponse>(page);
	}

	public async Task<bool> DeleteAsync(Guid subId, Guid id)
	{
		var page = await _db.Pages.Include(p => p.Site).FirstOrDefaultAsync(p => p.Id == id && p.Site.SubscriptionId == subId);
		if (page is null) return false;

		_db.Pages.Remove(page);
		await _db.SaveChangesAsync();
		return true;
	}
}
