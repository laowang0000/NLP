using Microsoft.AspNetCore.Mvc;
using TnlBrandSentiment.Web.Models;
using TnlBrandSentiment.Web.Services;

namespace TnlBrandSentiment.Web.Controllers;

public sealed class AnalyzeController(CsvDatasetService datasets, ModelApiPredictionService modelApi) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.ModelApiOnline = await modelApi.IsOnlineAsync();
        return View(Build());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string reviewText, string brand, string campaign)
    {
        ViewBag.ModelApiOnline = await modelApi.IsOnlineAsync();
        if (string.IsNullOrWhiteSpace(reviewText))
        {
            ModelState.AddModelError(nameof(reviewText), "Enter a campaign reaction before analysis.");
            return View(Build(reviewText, brand, campaign));
        }

        AnalyzeResult result;
        try
        {
            result = await modelApi.AnalyzeAsync(reviewText);
        }
        catch
        {
            result = DemoPredictionService.Analyze(reviewText);
        }

        return View(Build(reviewText, brand, campaign, result));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile? csvFile)
    {
        var modelApiOnline = await modelApi.IsOnlineAsync();
        ViewBag.ModelApiOnline = modelApiOnline;
        if (csvFile is null || csvFile.Length == 0)
        {
            return View("Index", Build(uploadError: "Choose a non-empty CSV file."));
        }

        if (csvFile.Length > 10 * 1024 * 1024)
        {
            return View("Index", Build(uploadError: "The CSV file must be 10 MB or smaller."));
        }

        try
        {
            using var stream = csvFile.OpenReadStream();
            var snapshot = datasets.LoadUpload(stream, csvFile.FileName);
            var batchResult = HasUsableLabels(snapshot)
                ? BuildBatchResultFromLabels(snapshot)
                : await BuildBatchResultAsync(snapshot, modelApiOnline);
            return View("Index", Build(
                uploadedSnapshot: snapshot,
                batchResult: batchResult,
                uploadMessage: $"{snapshot.DatasetPath} analyzed successfully with {snapshot.TotalRows} rows."));
        }
        catch (InvalidDataException ex)
        {
            return View("Index", Build(uploadError: ex.Message));
        }
    }

    private AnalyzePageViewModel Build(
        string review = "",
        string brand = "",
        string campaign = "",
        AnalyzeResult? result = null,
        BatchAnalyzeResult? batchResult = null,
        DatasetSnapshot? uploadedSnapshot = null,
        string uploadMessage = "",
        string uploadError = "")
    {
        var data = datasets.Load();
        return new AnalyzePageViewModel
        {
            ReviewText = review,
            Brand = brand,
            Campaign = campaign,
            Result = result,
            BatchResult = batchResult,
            Brands = data.Records.Select(x => x.Brand).Where(x => x.Length > 0).Distinct().Order().ToList(),
            Campaigns = data.Records.Select(x => x.Campaign).Where(x => x.Length > 0).Distinct().Order().Take(50).ToList(),
            UploadedSnapshot = uploadedSnapshot,
            UploadedPreviewRows = uploadedSnapshot?.Records.Take(5).ToList() ?? [],
            UploadMessage = uploadMessage,
            UploadError = uploadError
        };
    }

    private static bool HasUsableLabels(DatasetSnapshot snapshot)
    {
        var hasOverallLabels = snapshot.Sentiment.Total == snapshot.TotalRows;
        var hasAspectLabels = snapshot.Aspects.Any(x => x.Mentioned + x.NotMentioned == snapshot.TotalRows);
        return hasOverallLabels && hasAspectLabels;
    }

    private static BatchAnalyzeResult BuildBatchResultFromLabels(DatasetSnapshot snapshot) => new()
    {
        FileName = snapshot.DatasetPath,
        TotalRows = snapshot.TotalRows,
        UsedModelApi = false,
        AnalysisSource = "CSV label summary",
        OverallSentiment = snapshot.Sentiment,
        Aspects = EnsureRequiredAspects(snapshot.Aspects)
    };

    private async Task<BatchAnalyzeResult> BuildBatchResultAsync(DatasetSnapshot snapshot, bool modelApiOnline)
    {
        var overall = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["Positive"] = 0,
            ["Neutral"] = 0,
            ["Negative"] = 0
        };
        var aspectCounts = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
        foreach (var aspect in new[] { "Promo", "Payment", "Experience" })
        {
            aspectCounts[aspect] = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                ["Positive"] = 0,
                ["Neutral"] = 0,
                ["Negative"] = 0,
                ["Not Mentioned"] = 0
            };
        }

        var usedModelApi = modelApiOnline;
        foreach (var row in snapshot.Records)
        {
            AnalyzeResult result;
            if (usedModelApi)
            {
                try
                {
                    result = await modelApi.AnalyzeAsync(row.Review);
                }
                catch
                {
                    usedModelApi = false;
                    result = DemoPredictionService.Analyze(row.Review);
                }
            }
            else
            {
                result = DemoPredictionService.Analyze(row.Review);
            }

            Count(overall, result.OverallSentiment);
            foreach (var aspect in aspectCounts.Keys)
            {
                var sentiment = result.Aspects.FirstOrDefault(x => x.Name.Equals(aspect, StringComparison.OrdinalIgnoreCase))?.Sentiment
                    ?? "Not Mentioned";
                Count(aspectCounts[aspect], sentiment);
            }
        }

        return new BatchAnalyzeResult
        {
            FileName = snapshot.DatasetPath,
            TotalRows = snapshot.TotalRows,
            UsedModelApi = usedModelApi,
            AnalysisSource = usedModelApi ? "RoBERTa API prediction" : "Fallback demo prediction",
            OverallSentiment = new SentimentSummary
            {
                Positive = overall["Positive"],
                Neutral = overall["Neutral"],
                Negative = overall["Negative"]
            },
            Aspects = aspectCounts.Select(item => new AspectSummary
            {
                Name = item.Key,
                Positive = item.Value["Positive"],
                Neutral = item.Value["Neutral"],
                Negative = item.Value["Negative"],
                NotMentioned = item.Value["Not Mentioned"]
            }).ToList()
        };
    }

    private static List<AspectSummary> EnsureRequiredAspects(List<AspectSummary> aspects)
    {
        var output = new List<AspectSummary>();
        foreach (var name in new[] { "Promo", "Payment", "Experience" })
        {
            output.Add(aspects.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                ?? new AspectSummary { Name = name });
        }
        return output;
    }

    private static void Count(Dictionary<string, int> counts, string label)
    {
        var clean = string.IsNullOrWhiteSpace(label) ? "Not Mentioned" : label.Trim();
        if (!counts.ContainsKey(clean)) clean = "Neutral";
        counts[clean]++;
    }
}
