using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;
using TnlBrandSentiment.Web.Models;

namespace TnlBrandSentiment.Web.Services;

public sealed class CsvDatasetService
{
    private readonly string _root;
    private readonly object _gate = new();
    private DatasetSnapshot? _cache;

    public CsvDatasetService(string repositoryRoot) => _root = repositoryRoot;

    public DatasetSnapshot Load()
    {
        lock (_gate) return _cache ??= LoadCore();
    }

    public DatasetSnapshot LoadUpload(Stream csvStream, string fileName)
    {
        if (!Path.GetExtension(fileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Only CSV files are supported.");

        var rows = ReadRows(csvStream);
        if (rows.Count == 0) throw new InvalidDataException("The uploaded CSV does not contain any data rows.");
        var hasReview = rows[0].Keys.Any(key => key.Equals("Review", StringComparison.OrdinalIgnoreCase)
            || key.Equals("comment_text", StringComparison.OrdinalIgnoreCase)
            || key.Equals("text", StringComparison.OrdinalIgnoreCase));
        if (!hasReview) throw new InvalidDataException("The CSV must contain a Review, comment_text, or text column.");

        var records = rows.Select(ToReviewRecord).Where(x => !string.IsNullOrWhiteSpace(x.Review)).ToList();
        if (records.Count == 0) throw new InvalidDataException("The uploaded CSV contains no usable review text.");
        var aspectNames = FindAspectNames(rows);
        return new DatasetSnapshot
        {
            DatasetPath = Path.GetFileName(fileName),
            IsUploaded = true,
            Records = records,
            Sentiment = BuildSentiment(records),
            Aspects = aspectNames.Select(name => BuildAspect(name, records)).ToList(),
            Quality = BuildQuality(records)
        };
    }

    private DatasetSnapshot LoadCore()
    {
        var candidates = new[]
        {
            "tnl6323_dataset_v5_experience_uniform_outputs/malaysia_brand_campaign_reactions_v5_experience_solid_absa_uniform.csv",
            "data/final_training_dataset_v5_absa_promo_payment_experience_experience_improved_v2.csv",
            "data/final_training_dataset_v5_absa_promo_payment_experience.csv"
        };
        var path = candidates.Select(Relative).FirstOrDefault(File.Exists);
        if (path is null) return DemoSnapshot();

        var rows = ReadRows(path);
        var records = rows.Select(ToReviewRecord).Where(x => !string.IsNullOrWhiteSpace(x.Review)).ToList();
        AttachSourceMetadata(records);
        var aspectNames = FindAspectNames(rows);

        return new DatasetSnapshot
        {
            DatasetPath = Path.GetRelativePath(_root, path),
            IsDemo = false,
            Records = records,
            Sentiment = BuildSentiment(records),
            Aspects = aspectNames.Select(name => BuildAspect(name, records)).ToList(),
            Metrics = LoadMetrics(),
            Quality = BuildQuality(records)
        };
    }

    private string Relative(string path) => Path.GetFullPath(Path.Combine(_root, path.Replace('/', Path.DirectorySeparatorChar)));

    private static List<Dictionary<string, string>> ReadRows(string path)
    {
        using var parser = new TextFieldParser(path);
        return ReadRows(parser);
    }

    private static List<Dictionary<string, string>> ReadRows(Stream stream)
    {
        using var parser = new TextFieldParser(stream, Encoding.UTF8, true, true);
        return ReadRows(parser);
    }

    private static List<Dictionary<string, string>> ReadRows(TextFieldParser parser)
    {
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;
        var headers = parser.ReadFields() ?? [];
        var rows = new List<Dictionary<string, string>>();
        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields() ?? [];
            var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < headers.Length; i++) row[headers[i].Trim()] = i < fields.Length ? fields[i].Trim() : "";
            rows.Add(row);
        }
        return rows;
    }

    private static string Pick(Dictionary<string, string> row, params string[] names)
    {
        foreach (var name in names) if (row.TryGetValue(name, out var value)) return value;
        return "";
    }

    private static ReviewRecord ToReviewRecord(Dictionary<string, string> row)
    {
        var aspects = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in new[] { "Promo", "Trust", "Payment", "Experience" })
        {
            var value = Pick(row, name, $"{name}_sentiment", name.ToLowerInvariant());
            if (!string.IsNullOrWhiteSpace(value)) aspects[name] = NormaliseLabel(value);
        }
        return new ReviewRecord
        {
            Id = Pick(row, "ID", "id"),
            Review = Pick(row, "Review", "comment_text", "text"),
            OverallSentiment = NormaliseLabel(Pick(row, "Overall Sentiment", "sentiment_label", "overall_sentiment")),
            Brand = Pick(row, "Brand", "brand"),
            Campaign = Pick(row, "Campaign", "campaign_name", "campaign_topic"),
            AspectLabels = aspects
        };
    }

    private static string NormaliseLabel(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "Not Mentioned";
        var clean = value.Replace('_', ' ').Trim();
        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(clean.ToLowerInvariant());
    }

    private static List<string> FindAspectNames(List<Dictionary<string, string>> rows)
    {
        if (rows.Count == 0) return [];
        return new[] { "Promo", "Trust", "Payment", "Experience" }
            .Where(name => rows[0].Keys.Any(key => key.Equals(name, StringComparison.OrdinalIgnoreCase) || key.Equals($"{name}_sentiment", StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    private static SentimentSummary BuildSentiment(List<ReviewRecord> records) => new()
    {
        Positive = records.Count(x => x.OverallSentiment.Equals("Positive", StringComparison.OrdinalIgnoreCase)),
        Neutral = records.Count(x => x.OverallSentiment.Equals("Neutral", StringComparison.OrdinalIgnoreCase)),
        Negative = records.Count(x => x.OverallSentiment.Equals("Negative", StringComparison.OrdinalIgnoreCase))
    };

    private static AspectSummary BuildAspect(string name, List<ReviewRecord> records)
    {
        var labels = records.Select(x => x.AspectLabels.TryGetValue(name, out var value) ? value : "Not Mentioned").ToList();
        return new AspectSummary
        {
            Name = name,
            Positive = labels.Count(x => x.Equals("Positive", StringComparison.OrdinalIgnoreCase)),
            Neutral = labels.Count(x => x.Equals("Neutral", StringComparison.OrdinalIgnoreCase)),
            Negative = labels.Count(x => x.Equals("Negative", StringComparison.OrdinalIgnoreCase)),
            NotMentioned = labels.Count(x => x.Equals("Not Mentioned", StringComparison.OrdinalIgnoreCase))
        };
    }

    private void AttachSourceMetadata(List<ReviewRecord> records)
    {
        var path = Relative("data/final_training_dataset_v5_balanced_600.csv");
        if (!File.Exists(path)) return;
        var source = ReadRows(path).ToDictionary(x => Pick(x, "id", "ID"), StringComparer.OrdinalIgnoreCase);
        foreach (var record in records)
        {
            if (!source.TryGetValue(record.Id, out var row)) continue;
            record.SourcePlatform = Pick(row, "source_platform");
            record.IsSynthetic = Pick(row, "is_synthetic");
            record.SourceUrl = Pick(row, "source_url");
            record.SourceCommentUrl = Pick(row, "source_comment_url");
        }
    }

    private List<MetricRecord> LoadMetrics()
    {
        var path = Relative("results_summary/stable_v2_metrics_summary.csv");
        if (!File.Exists(path)) return [];
        return ReadRows(path).Select(row => new MetricRecord
        {
            Section = Pick(row, "section"),
            Metric = Pick(row, "metric"),
            Value = double.TryParse(Pick(row, "value"), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0
        }).ToList();
    }

    private DataQualitySummary BuildQuality(List<ReviewRecord> records)
    {
        var known = records.Where(x => !x.IsSynthetic.Equals("Not provided", StringComparison.OrdinalIgnoreCase)).ToList();
        var validationPath = Relative("tnl6323_dataset_v5_experience_uniform_outputs/format_validation_check.csv");
        return new DataQualitySummary
        {
            RealRows = known.Count(x => x.IsSynthetic.Equals("no", StringComparison.OrdinalIgnoreCase) || x.IsSynthetic.Equals("false", StringComparison.OrdinalIgnoreCase)),
            SyntheticRows = known.Count(x => x.IsSynthetic.Equals("yes", StringComparison.OrdinalIgnoreCase) || x.IsSynthetic.Equals("true", StringComparison.OrdinalIgnoreCase)),
            MissingCommentUrls = records.Count(x => string.IsNullOrWhiteSpace(x.SourceCommentUrl) || x.SourceCommentUrl.Equals("not_available", StringComparison.OrdinalIgnoreCase)),
            MissingSourceUrls = records.Count(x => string.IsNullOrWhiteSpace(x.SourceUrl) || x.SourceUrl.Equals("not_available", StringComparison.OrdinalIgnoreCase)),
            LowInformationRows = null,
            FormatValidationStatus = File.Exists(validationPath) ? "Validation file available" : "Validation file not found"
        };
    }

    private DatasetSnapshot DemoSnapshot()
    {
        var records = new List<ReviewRecord>
        {
            new() { Id = "DEMO-1", Review = "The cashback offer is useful.", Brand = "Demo Brand", Campaign = "Cashback", OverallSentiment = "Positive", AspectLabels = new() { ["Promo"] = "Positive", ["Experience"] = "Not Mentioned" } },
            new() { Id = "DEMO-2", Review = "The campaign terms are unclear.", Brand = "Demo Brand", Campaign = "Voucher", OverallSentiment = "Negative", AspectLabels = new() { ["Promo"] = "Negative", ["Experience"] = "Neutral" } },
            new() { Id = "DEMO-3", Review = "The reward was credited normally.", Brand = "Demo Brand", Campaign = "Reward points", OverallSentiment = "Neutral", AspectLabels = new() { ["Promo"] = "Neutral", ["Experience"] = "Positive" } }
        };
        return new DatasetSnapshot
        {
            DatasetPath = "Dataset file not found - demo-only fallback",
            IsDemo = true,
            Records = records,
            Sentiment = BuildSentiment(records),
            Aspects = new[] { "Promo", "Experience" }.Select(x => BuildAspect(x, records)).ToList(),
            Quality = new DataQualitySummary()
        };
    }
}
