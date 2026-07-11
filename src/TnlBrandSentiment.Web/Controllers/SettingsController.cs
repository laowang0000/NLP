using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class SettingsController(CsvDatasetService datasets, ModelApiPredictionService modelApi, IConfiguration configuration) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ModelApiOnline = await modelApi.IsOnlineAsync();
        ViewBag.ModelApiBaseUrl = configuration["ModelApi:BaseUrl"] ?? "http://127.0.0.1:8000";
        return View(datasets.Load());
    }
}
