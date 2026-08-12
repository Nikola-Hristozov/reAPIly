using AutoMapper;
using CmsApiLambda.Data.DbContexts;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;
using Microsoft.EntityFrameworkCore;

namespace CmsApiLambda.Application.Services;

public class ItemService : IItemService
{
	private readonly CmsDbContext _db;
	private readonly IMapper _mapper;
	public ItemService(CmsDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

	public async Task<List<GetItemResponse>> ListByComponentAsync(Guid subId, Guid componentId)
	{
		var items = await _db.Items
			.AsNoTracking()
			.Where(i => i.SubscriptionId == subId && i.ComponentId == componentId)
			.OrderBy(i => i.CreatedAt)
			.ToListAsync();

		return _mapper.Map<List<GetItemResponse>>(items);
	}

	public async Task<GetItemResponse?> GetAsync(Guid subId, Guid id)
	{
		var item = await _db.Items.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id && i.SubscriptionId == subId);
		return item is null ? null : _mapper.Map<GetItemResponse>(item);
	}

	public async Task<CreateItemResponse> CreateAsync(Guid subId, CreateItemRequest dto)
	{
		var comp = await _db.Components.FirstOrDefaultAsync(c => c.Id == dto.ComponentId && c.SubscriptionId == subId);
		if (comp is null) throw new InvalidOperationException("Invalid component.");

		var entity = _mapper.Map<ItemEntity>(dto);
		entity.Id = Guid.NewGuid();
		entity.SubscriptionId = subId;
		entity.CreatedAt = entity.UpdatedAt = DateTime.UtcNow;

		_db.Items.Add(entity);
		await _db.SaveChangesAsync();

		return _mapper.Map<CreateItemResponse>(entity);
	}

	public async Task<EditItemResponse?> UpdateAsync(Guid subId, Guid id, EditItemRequest dto)
	{
		var entity = await _db.Items.FirstOrDefaultAsync(i => i.Id == id && i.SubscriptionId == subId);
		if (entity is null) return null;

		_mapper.Map(dto, entity);
		entity.UpdatedAt = DateTime.UtcNow;

		await _db.SaveChangesAsync();
		return _mapper.Map<EditItemResponse>(entity);
	}

	public async Task<bool> DeleteAsync(Guid subId, Guid id)
	{
		var entity = await _db.Items.FirstOrDefaultAsync(i => i.Id == id && i.SubscriptionId == subId);
		if (entity is null) return false;

		_db.Items.Remove(entity);
		await _db.SaveChangesAsync();
		return true;
	}
}
