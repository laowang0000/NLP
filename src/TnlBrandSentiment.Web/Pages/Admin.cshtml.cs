using BrandPulseRazor.Models;
using BrandPulseRazor.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BrandPulseRazor.Pages;

public class AdminModel(IDatasetService datasetService, IModelApiClient modelApiClient) : PageModel
{
    public DatasetOverview Overview { get; private set; } = default!;
    public ApiHealth Health { get; private set; } = new(false, "Not checked");

    public async Task OnGetAsync()
    {
        Overview = datasetService.GetOverview();
        Health = await modelApiClient.CheckHealthAsync();
    }
}
