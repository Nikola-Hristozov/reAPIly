using CmsApiLambda.DataContracts.DTOs.Requests;
using CmsApiLambda.DataContracts.DTOs.Responses;

namespace CmsApiLambda.Application.Services;

public interface IAuthService
{
	Task<Result<AuthenticationResponse, string>> RegisterAsync(RegisterRequest dto);
	Task<Result<AuthenticationResponse, string>> LoginAsync(LoginRequest dto);
}

public interface ISiteService
{
	Task<List<GetSiteResponse>> ListAsync(Guid subscriptionId);
	Task<GetSiteResponse?> GetAsync(Guid subscriptionId, Guid id);
	Task<CreateSiteResponse> CreateAsync(Guid subscriptionId, CreateSiteRequest dto);
	Task<EditSiteResponse?> UpdateAsync(Guid subscriptionId, Guid id, EditSiteRequest dto);
	Task<bool> DeleteAsync(Guid subscriptionId, Guid id);
}

public interface IPageService
{
	Task<List<GetPageResponse>> ListBySiteAsync(Guid subscriptionId, Guid siteId);
	Task<GetPageResponse?> GetTreeAsync(Guid subscriptionId, Guid id);
	Task<CreatePageResponse> CreateAsync(Guid subscriptionId, CreatePageRequest dto);
	Task<EditPageResponse?> UpdateAsync(Guid subscriptionId, Guid id, EditPageRequest dto);
	Task<bool> DeleteAsync(Guid subscriptionId, Guid id);
}

public interface IComponentService
{
	Task<List<GetComponentResponse>> ListByPageAsync(Guid subscriptionId, Guid pageId);
	Task<GetComponentResponse?> GetWithChildrenAsync(Guid subscriptionId, Guid id);
	Task<CreateComponentResponse> CreateAsync(Guid subscriptionId, CreateComponentRequest dto);
	Task<EditComponentResponse?> UpdateAsync(Guid subscriptionId, Guid id, EditComponentRequest dto);
	Task<bool> DeleteAsync(Guid subscriptionId, Guid id);
}

public interface IItemService
{
	Task<List<GetItemResponse>> ListByComponentAsync(Guid subscriptionId, Guid componentId);
	Task<GetItemResponse?> GetAsync(Guid subscriptionId, Guid id);
	Task<CreateItemResponse> CreateAsync(Guid subscriptionId, CreateItemRequest dto);
	Task<EditItemResponse?> UpdateAsync(Guid subscriptionId, Guid id, EditItemRequest dto);
	Task<bool> DeleteAsync(Guid subscriptionId, Guid id);
}

public interface IDashboardService
{
	Task<DashboardMetricsResponse> GetMetricsAsync(Guid subscriptionId);
}

public readonly record struct Result<TOk, TErr>(TOk? Ok, TErr? Err)
{
	public static Result<TOk, TErr> FromOk(TOk ok) => new(ok, default);
	public static Result<TOk, TErr> FromErr(TErr err) => new(default, err);
	public T Match<T>(Func<TOk, T> ok, Func<TErr, T> err) => Ok is not null ? ok(Ok) : err(Err!);
}
