using BrandPulseRazor.Models;
using BrandPulseRazor.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BrandPulseRazor.Pages;

public class QualityModel(IDatasetService datasetService) : PageModel
{
    public DatasetOverview Overview { get; private set; } = default!;

    public void OnGet()
    {
        Overview = datasetService.GetOverview();
    }
}
