using BrandPulseRazor.Models;
using BrandPulseRazor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BrandPulseRazor.Pages;

public class AnalyzeModel(IModelApiClient modelApiClient) : PageModel
{
    [BindProperty]
    public string Review { get; set; } = "The Shopee voucher looks attractive but the cashback is capped too low to be useful.";

    public ModelPrediction? Prediction { get; private set; }
    public ApiHealth? Health { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync()
    {
        Health = await modelApiClient.CheckHealthAsync();
    }

    public async Task OnPostAsync()
    {
        Health = await modelApiClient.CheckHealthAsync();
        if (string.IsNullOrWhiteSpace(Review))
        {
            ErrorMessage = "Please enter a review.";
            return;
        }

        try
        {
            Prediction = await modelApiClient.PredictAsync(Review);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Model API is not ready: {ex.Message}";
        }
    }
}
