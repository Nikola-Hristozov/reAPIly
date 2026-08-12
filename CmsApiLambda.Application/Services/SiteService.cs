using AutoMapper;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Application.Services;

public class SiteService : ISiteService
{
	private readonly CmsDbContext _db;
	private readonly IMapper _mapper;
	public SiteService(CmsDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

	public async Task<List<GetSiteResponse>> ListAsync(Guid subId)
	{
		var sites = await _db.Sites
			.AsNoTracking()
			.Where(s => s.SubscriptionId == subId)
			.OrderBy(s => s.CreatedAt)
			.ToListAsync();
		return _mapper.Map<List<GetSiteResponse>>(sites);
	}

	public async Task<GetSiteResponse?> GetAsync(Guid subId, Guid id)
	{
		var site = await _db.Sites
			.AsNoTracking()
			.Where(s => s.Id == id && s.SubscriptionId == subId)
			.Include(s => s.Pages)
			.AsSplitQuery()
			.FirstOrDefaultAsync();
		return site is null ? null : _mapper.Map<GetSiteResponse>(site);
	}

	public async Task<CreateSiteResponse> CreateAsync(Guid subId, CreateSiteRequest dto)
	{
		var site = _mapper.Map<SiteEntity>(dto);
		site.Id = Guid.NewGuid();
		site.SubscriptionId = subId;
		site.CreatedAt = site.UpdatedAt = DateTime.UtcNow;

		_db.Sites.Add(site);
		await _db.SaveChangesAsync();

		return _mapper.Map<CreateSiteResponse>(site);
	}

	public async Task<EditSiteResponse?> UpdateAsync(Guid subId, Guid id, EditSiteRequest dto)
	{
		var site = await _db.Sites.FirstOrDefaultAsync(s => s.Id == id && s.SubscriptionId == subId);
		if (site is null) return null;

		_mapper.Map(dto, site);
		site.UpdatedAt = DateTime.UtcNow;
		site.PublishedAt = site.Status == "published" ? site.PublishedAt ?? DateTime.UtcNow : null;

		await _db.SaveChangesAsync();
		return _mapper.Map<EditSiteResponse>(site);
	}

	public async Task<bool> DeleteAsync(Guid subId, Guid id)
	{
		var site = await _db.Sites.FirstOrDefaultAsync(s => s.Id == id && s.SubscriptionId == subId);
		if (site is null) return false;
		_db.Sites.Remove(site);
		await _db.SaveChangesAsync();
		return true;
	}
}
