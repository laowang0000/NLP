using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Models;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class AnalyzeController(CsvDatasetService datasets) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(Build());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(string reviewText, string brand, string campaign)
    {
        if (string.IsNullOrWhiteSpace(reviewText))
        {
            ModelState.AddModelError(nameof(reviewText), "Enter a campaign reaction before analysis.");
            return View(Build(reviewText, brand, campaign));
        }
        return View(Build(reviewText, brand, campaign, DemoPredictionService.Analyze(reviewText)));
    }

    private AnalyzePageViewModel Build(string review = "", string brand = "", string campaign = "", AnalyzeResult? result = null)
    {
        var data = datasets.Load();
        return new AnalyzePageViewModel
        {
            ReviewText = review,
            Brand = brand,
            Campaign = campaign,
            Result = result,
            Brands = data.Records.Select(x => x.Brand).Where(x => x.Length > 0).Distinct().Order().ToList(),
            Campaigns = data.Records.Select(x => x.Campaign).Where(x => x.Length > 0).Distinct().Order().Take(50).ToList()
        };
    }
}
