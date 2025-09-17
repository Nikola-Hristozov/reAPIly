using AutoMapper;
using CmsApiLambda.Entities;
using CmsApiLambda.DTOs;

namespace CmsApiLambda;

public class CmsMappingProfile : Profile
{
    public CmsMappingProfile()
    {
        CreateMap<SiteEntity, SiteDto>().ReverseMap();
        CreateMap<PageEntity, PageDto>().ReverseMap();
        CreateMap<ComponentEntity, ComponentDto>().ReverseMap();
        CreateMap<ItemEntity, ItemDto>().ReverseMap();
        CreateMap<FeatureEntity, FeatureDto>().ReverseMap();
        CreateMap<SubscriptionEntity, SubscriptionDto>().ReverseMap();
    }
}
