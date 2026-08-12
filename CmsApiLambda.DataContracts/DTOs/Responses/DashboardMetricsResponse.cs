namespace CmsApiLambda.DataContracts.DTOs.Responses;

public sealed class DashboardMetricsResponse
{
    public int FullyPublished { get; init; }
    public int DraftSites { get; init; }
    public int PublishedWithDraftPages { get; init; }
    public int ArchivedSites { get; init; }
}
