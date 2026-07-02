using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Models;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class DatasetController(CsvDatasetService datasets) : Controller
{
    public IActionResult Index(string search = "", string sentiment = "", string brand = "")
    {
        return View(BuildPage(datasets.Load(), search, sentiment, brand));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public IActionResult Upload(IFormFile? csvFile)
    {
        if (csvFile is null || csvFile.Length == 0)
            return View("Index", BuildPage(datasets.Load(), uploadError: "Choose a non-empty CSV file."));
        if (csvFile.Length > 10 * 1024 * 1024)
            return View("Index", BuildPage(datasets.Load(), uploadError: "The CSV file must be 10 MB or smaller."));

        try
        {
            using var stream = csvFile.OpenReadStream();
            var snapshot = datasets.LoadUpload(stream, csvFile.FileName);
            return View("Index", BuildPage(snapshot, uploadMessage: $"{snapshot.DatasetPath} loaded successfully with {snapshot.TotalRows} rows."));
        }
        catch (InvalidDataException ex)
        {
            return View("Index", BuildPage(datasets.Load(), uploadError: ex.Message));
        }
    }

    private static DatasetPageViewModel BuildPage(DatasetSnapshot snapshot, string search = "", string sentiment = "", string brand = "", string uploadMessage = "", string uploadError = "")
    {
        var rows = snapshot.Records.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search)) rows = rows.Where(x => x.Review.Contains(search, StringComparison.OrdinalIgnoreCase) || x.Campaign.Contains(search, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(sentiment)) rows = rows.Where(x => x.OverallSentiment.Equals(sentiment, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(brand)) rows = rows.Where(x => x.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));
        return new DatasetPageViewModel
        {
            Snapshot = snapshot,
            Records = rows.Take(100).ToList(),
            Search = search,
            Sentiment = sentiment,
            Brand = brand,
            UploadMessage = uploadMessage,
            UploadError = uploadError
        };
    }
}
