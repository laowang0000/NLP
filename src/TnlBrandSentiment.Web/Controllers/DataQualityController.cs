using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class DataQualityController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Admin", new { section = "audit" });
}
