using AutoMapper;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Application.Services;

public class ComponentService : IComponentService
{
	private readonly CmsDbContext _db;
	private readonly IMapper _mapper;
	public ComponentService(CmsDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

	public async Task<List<GetComponentResponse>> ListByPageAsync(Guid subId, Guid pageId)
	{
		var comps = await _db.Components
			.AsNoTracking()
			.Where(c => c.PageId == pageId && c.SubscriptionId == subId)
			.OrderBy(c => c.SortOrder)
			.ToListAsync();

		return _mapper.Map<List<GetComponentResponse>>(comps);
	}

	public async Task<GetComponentResponse?> GetWithChildrenAsync(Guid subId, Guid id)
	{
		var comp = await _db.Components
			.AsNoTracking()
			.Where(c => c.Id == id && c.SubscriptionId == subId)
			.Include(c => c.Items)
			.Include(c => c.ChildComponents).ThenInclude(cc => cc.Items)
			.AsSplitQuery()
			.FirstOrDefaultAsync();

		return comp is null ? null : _mapper.Map<GetComponentResponse>(comp);
	}

	public async Task<CreateComponentResponse> CreateAsync(Guid subId, CreateComponentRequest dto)
	{
		var page = await _db.Pages.FirstOrDefaultAsync(p => p.Id == dto.PageId && p.SubscriptionId == subId);
		if (page is null) throw new InvalidOperationException("Invalid page.");

		var entity = _mapper.Map<ComponentEntity>(dto);
		entity.Id = Guid.NewGuid();
		entity.SubscriptionId = subId;
		entity.CreatedAt = entity.UpdatedAt = DateTime.UtcNow;

		_db.Components.Add(entity);
		await _db.SaveChangesAsync();

		return _mapper.Map<CreateComponentResponse>(entity);
	}

	public async Task<EditComponentResponse?> UpdateAsync(Guid subId, Guid id, EditComponentRequest dto)
	{
		var comp = await _db.Components.FirstOrDefaultAsync(c => c.Id == id && c.SubscriptionId == subId);
		if (comp is null) return null;

		_mapper.Map(dto, comp);
		comp.UpdatedAt = DateTime.UtcNow;

		await _db.SaveChangesAsync();
		return _mapper.Map<EditComponentResponse>(comp);
	}

	public async Task<bool> DeleteAsync(Guid subId, Guid id)
	{
		var comp = await _db.Components.FirstOrDefaultAsync(c => c.Id == id && c.SubscriptionId == subId);
		if (comp is null) return false;

		_db.Components.Remove(comp);
		await _db.SaveChangesAsync();
		return true;
	}
}
