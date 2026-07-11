using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class AdminController(CsvDatasetService datasets, ModelApiPredictionService modelApi) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ModelApiOnline = await modelApi.IsOnlineAsync();
        return View(datasets.Load());
    }
}
