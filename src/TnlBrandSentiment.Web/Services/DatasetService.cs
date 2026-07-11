using BrandPulseRazor.Models;
using Microsoft.VisualBasic.FileIO;

namespace BrandPulseRazor.Services;

public sealed class DatasetService(IWebHostEnvironment environment) : IDatasetService
{
    private readonly Lazy<IReadOnlyList<CampaignReview>> _reviews = new(() =>
    {
        var path = Path.Combine(
            environment.ContentRootPath,
            "Data",
            "final_training_dataset_v5_absa_promo_payment_experience_experience_improved_v2.csv");

        if (!File.Exists(path))
        {
            return Array.Empty<CampaignReview>();
        }

        using var parser = new TextFieldParser(path);
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;

        var headers = parser.ReadFields() ?? [];
        var index = headers
            .Select((header, i) => new { Key = NormalizeHeader(header), Index = i })
            .ToDictionary(x => x.Key, x => x.Index);

        var rows = new List<CampaignReview>();
        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields() ?? [];
            rows.Add(new CampaignReview
            {
                Id = Get(fields, index, "id"),
                Review = Get(fields, index, "review"),
                Brand = Get(fields, index, "brand"),
                Campaign = Get(fields, index, "campaign"),
                OverallSentiment = NormalizeLabel(Get(fields, index, "overallsentiment")),
                Promo = NormalizeLabel(Get(fields, index, "promo")),
                Payment = NormalizeLabel(Get(fields, index, "payment")),
                Experience = NormalizeLabel(Get(fields, index, "experience"))
            });
        }

        return rows;
    });

    public IReadOnlyList<CampaignReview> GetReviews() => _reviews.Value;

    public DatasetOverview GetOverview()
    {
        var reviews = GetReviews();
        var aspects = new[]
        {
            BuildAspectSummary("Promo", reviews.Select(x => x.Promo)),
            BuildAspectSummary("Payment", reviews.Select(x => x.Payment)),
            BuildAspectSummary("Experience", reviews.Select(x => x.Experience))
        };

        var overall = reviews
            .GroupBy(x => x.OverallSentiment)
            .Select(x => new LabelCount(x.Key, x.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();

        return new DatasetOverview(
            reviews.Count,
            overall,
            aspects,
            reviews.Count(x => IsNotMentioned(x.Promo) && IsNotMentioned(x.Payment) && IsNotMentioned(x.Experience)),
            reviews.Count(IsShortReview),
            reviews.Select(x => x.Brand).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            reviews.Select(x => x.Campaign).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    public IReadOnlyList<CampaignReview> Search(string? query, string? sentiment, string? aspect, int take = 80)
    {
        IEnumerable<CampaignReview> results = GetReviews();

        if (!string.IsNullOrWhiteSpace(query))
        {
            results = results.Where(x =>
                Contains(x.Review, query) ||
                Contains(x.Brand, query) ||
                Contains(x.Campaign, query));
        }

        if (!string.IsNullOrWhiteSpace(sentiment) && sentiment != "All")
        {
            results = results.Where(x => string.Equals(x.OverallSentiment, sentiment, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(aspect) && aspect != "All")
        {
            results = results.Where(x => aspect switch
            {
                "Promo" => !IsNotMentioned(x.Promo),
                "Payment" => !IsNotMentioned(x.Payment),
                "Experience" => !IsNotMentioned(x.Experience),
                _ => true
            });
        }

        return results.Take(take).ToList();
    }

    private static AspectSummary BuildAspectSummary(string aspect, IEnumerable<string> labels)
    {
        var list = labels.Select(NormalizeLabel).ToList();
        return new AspectSummary(
            aspect,
            list.Count(x => x == "Positive"),
            list.Count(x => x == "Neutral"),
            list.Count(x => x == "Negative"),
            list.Count(IsNotMentioned));
    }

    private static bool IsShortReview(CampaignReview review)
    {
        var words = review.Review.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return review.Review.Length < 28 || words.Length < 5;
    }

    private static bool Contains(string value, string query) =>
        value.Contains(query, StringComparison.OrdinalIgnoreCase);

    private static string Get(string[] fields, Dictionary<string, int> index, string key)
    {
        if (!index.TryGetValue(key, out var i) || i >= fields.Length)
        {
            return "";
        }

        return fields[i].Trim();
    }

    private static string NormalizeHeader(string value) =>
        new(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());

    private static bool IsNotMentioned(string value) =>
        string.Equals(NormalizeLabel(value), "Not Mentioned", StringComparison.OrdinalIgnoreCase);

    private static string NormalizeLabel(string value)
    {
        var label = value.Replace("_", " ").Trim();
        if (string.IsNullOrWhiteSpace(label))
        {
            return "";
        }

        return string.Join(' ', label
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..].ToLowerInvariant()));
    }
}
