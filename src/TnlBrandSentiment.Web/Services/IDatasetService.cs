using BrandPulseRazor.Models;

namespace BrandPulseRazor.Services;

public interface IDatasetService
{
    IReadOnlyList<CampaignReview> GetReviews();
    DatasetOverview GetOverview();
    IReadOnlyList<CampaignReview> Search(string? query, string? sentiment, string? aspect, int take = 80);
}
