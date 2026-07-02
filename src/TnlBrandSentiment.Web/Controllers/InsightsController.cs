using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class InsightsController(CsvDatasetService datasets) : Controller
{
    public IActionResult Index() => View(datasets.Load());
}
