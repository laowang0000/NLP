using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class DataQualityController(CsvDatasetService datasets) : Controller
{
    public IActionResult Index() => View(datasets.Load());
}
