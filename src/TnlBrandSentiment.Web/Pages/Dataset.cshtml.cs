using BrandPulseRazor.Models;
using BrandPulseRazor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BrandPulseRazor.Pages;

public class DatasetModel(IDatasetService datasetService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Query { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Sentiment { get; set; } = "All";

    [BindProperty(SupportsGet = true)]
    public string Aspect { get; set; } = "All";

    public IReadOnlyList<CampaignReview> Reviews { get; private set; } = [];
    public DatasetOverview Overview { get; private set; } = default!;

    public void OnGet()
    {
        Overview = datasetService.GetOverview();
        Reviews = datasetService.Search(Query, Sentiment, Aspect);
    }
}
