using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class HomeController(CsvDatasetService datasets) : Controller
{
    public IActionResult Index() => View(datasets.Load());
}
