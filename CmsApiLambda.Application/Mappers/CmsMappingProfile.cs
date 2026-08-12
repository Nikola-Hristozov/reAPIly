using AutoMapper;
using CmsApiLambda.Data.Entities;
using CmsApiLambda.DataContracts.DTOs.Models;
using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;

namespace CmsApiLambda.Application.Mappers;

public class CmsMappingProfile : Profile
{
	public CmsMappingProfile()
	{
		CreateMap<SiteEntity, SiteDto>();
		CreateMap<SiteEntity, GetSiteResponse>();
		CreateMap<SiteEntity, CreateSiteResponse>();
		CreateMap<SiteEntity, EditSiteResponse>();

		CreateMap<SiteDto, SiteEntity>()
			.ForMember(d => d.Pages, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore());
		CreateMap<CreateSiteRequest, SiteEntity>()
			.ForMember(d => d.Pages, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore());
		CreateMap<EditSiteRequest, SiteEntity>()
			.ForMember(d => d.Pages, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore());

		CreateMap<PageEntity, PageDto>()
			.ForMember(d => d.ChildPages, o => o.MapFrom(s => s.ChildPages))
			.ForMember(d => d.Components, o => o.MapFrom(s => s.Components));
		CreateMap<PageEntity, GetPageResponse>()
			.ForMember(d => d.ChildPages, o => o.MapFrom(s => s.ChildPages))
			.ForMember(d => d.Components, o => o.MapFrom(s => s.Components));
		CreateMap<PageEntity, CreatePageResponse>()
			.ForMember(d => d.ChildPages, o => o.MapFrom(s => s.ChildPages))
			.ForMember(d => d.Components, o => o.MapFrom(s => s.Components));
		CreateMap<PageEntity, EditPageResponse>()
			.ForMember(d => d.ChildPages, o => o.MapFrom(s => s.ChildPages))
			.ForMember(d => d.Components, o => o.MapFrom(s => s.Components));

		CreateMap<PageDto, PageEntity>()
			.ForMember(d => d.ChildPages, o => o.Ignore())
			.ForMember(d => d.Components, o => o.Ignore())
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Site, o => o.Ignore())
			.ForMember(d => d.ParentPage, o => o.Ignore());
		CreateMap<CreatePageRequest, PageEntity>()
			.ForMember(d => d.ChildPages, o => o.Ignore())
			.ForMember(d => d.Components, o => o.Ignore())
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Site, o => o.Ignore())
			.ForMember(d => d.ParentPage, o => o.Ignore());
		CreateMap<EditPageRequest, PageEntity>()
			.ForMember(d => d.ChildPages, o => o.Ignore())
			.ForMember(d => d.Components, o => o.Ignore())
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Site, o => o.Ignore())
			.ForMember(d => d.ParentPage, o => o.Ignore());

		CreateMap<ComponentEntity, ComponentDto>()
			.ForMember(d => d.ChildComponents, o => o.MapFrom(s => s.ChildComponents))
			.ForMember(d => d.Items, o => o.MapFrom(s => s.Items));
		CreateMap<ComponentEntity, GetComponentResponse>()
			.ForMember(d => d.ChildComponents, o => o.MapFrom(s => s.ChildComponents))
			.ForMember(d => d.Items, o => o.MapFrom(s => s.Items));
		CreateMap<ComponentEntity, CreateComponentResponse>()
			.ForMember(d => d.ChildComponents, o => o.MapFrom(s => s.ChildComponents))
			.ForMember(d => d.Items, o => o.MapFrom(s => s.Items));
		CreateMap<ComponentEntity, EditComponentResponse>()
			.ForMember(d => d.ChildComponents, o => o.MapFrom(s => s.ChildComponents))
			.ForMember(d => d.Items, o => o.MapFrom(s => s.Items));

		CreateMap<ComponentDto, ComponentEntity>()
			.ForMember(d => d.ChildComponents, o => o.Ignore())
			.ForMember(d => d.Items, o => o.Ignore())
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.CreatedAt, o => o.Ignore())
			.ForMember(d => d.UpdatedAt, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Page, o => o.Ignore())
			.ForMember(d => d.ParentComponent, o => o.Ignore());
		CreateMap<CreateComponentRequest, ComponentEntity>()
			.ForMember(d => d.ChildComponents, o => o.Ignore())
			.ForMember(d => d.Items, o => o.Ignore())
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.CreatedAt, o => o.Ignore())
			.ForMember(d => d.UpdatedAt, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Page, o => o.Ignore())
			.ForMember(d => d.ParentComponent, o => o.Ignore());
		CreateMap<EditComponentRequest, ComponentEntity>()
			.ForMember(d => d.ChildComponents, o => o.Ignore())
			.ForMember(d => d.Items, o => o.Ignore())
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.CreatedAt, o => o.Ignore())
			.ForMember(d => d.UpdatedAt, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Page, o => o.Ignore())
			.ForMember(d => d.ParentComponent, o => o.Ignore());

		CreateMap<ItemEntity, ItemDto>();
		CreateMap<ItemEntity, GetItemResponse>();
		CreateMap<ItemEntity, CreateItemResponse>();
		CreateMap<ItemEntity, EditItemResponse>();

		CreateMap<ItemDto, ItemEntity>()
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Component, o => o.Ignore());
		CreateMap<CreateItemRequest, ItemEntity>()
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Component, o => o.Ignore());
		CreateMap<EditItemRequest, ItemEntity>()
			.ForMember(d => d.SubscriptionId, o => o.Ignore())
			.ForMember(d => d.Subscription, o => o.Ignore())
			.ForMember(d => d.Component, o => o.Ignore());

		CreateMap<SubscriptionTypeEntity, SubscriptionTypeDto>();
		CreateMap<SubscriptionEntity, SubscriptionDto>();
		CreateMap<FeatureEntity, FeatureDto>();
	}
}

