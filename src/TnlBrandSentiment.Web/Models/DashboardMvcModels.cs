namespace TnlBrandSentiment.Web.Models;

public sealed class SentimentSummary
{
    public int Positive { get; init; }
    public int Neutral { get; init; }
    public int Negative { get; init; }
    public int Total => Positive + Neutral + Negative;
    public bool IsBalanced => Positive == Neutral && Neutral == Negative && Total > 0;
}

public sealed class AspectSummary
{
    public required string Name { get; init; }
    public int Positive { get; init; }
    public int Neutral { get; init; }
    public int Negative { get; init; }
    public int NotMentioned { get; init; }
    public int Mentioned => Positive + Neutral + Negative;
    public bool IsAvailable { get; init; } = true;
}

public sealed class ReviewRecord
{
    public string Id { get; init; } = "";
    public string Review { get; init; } = "";
    public string OverallSentiment { get; init; } = "";
    public string Brand { get; init; } = "";
    public string Campaign { get; init; } = "";
    public string SourcePlatform { get; set; } = "Not provided";
    public string IsSynthetic { get; set; } = "Not provided";
    public string Split { get; set; } = "Not provided";
    public string SourceUrl { get; set; } = "";
    public string SourceCommentUrl { get; set; } = "";
    public Dictionary<string, string> AspectLabels { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class MetricRecord
{
    public string Section { get; init; } = "";
    public string Metric { get; init; } = "";
    public double Value { get; init; }
}

public sealed class DataQualitySummary
{
    public int RealRows { get; init; }
    public int SyntheticRows { get; init; }
    public int MissingCommentUrls { get; init; }
    public int MissingSourceUrls { get; init; }
    public int? LowInformationRows { get; init; }
    public string FormatValidationStatus { get; init; } = "Validation file not found";
}

public sealed class DatasetSnapshot
{
    public required string DatasetPath { get; init; }
    public bool IsDemo { get; init; }
    public bool IsUploaded { get; init; }
    public List<ReviewRecord> Records { get; init; } = [];
    public required SentimentSummary Sentiment { get; init; }
    public List<AspectSummary> Aspects { get; init; } = [];
    public List<MetricRecord> Metrics { get; init; } = [];
    public required DataQualitySummary Quality { get; init; }
    public int TotalRows => Records.Count;
}

public sealed class AnalyzeResult
{
    public bool IsDemo { get; init; }
    public string OverallSentiment { get; init; } = "Neutral";
    public double? OverallConfidence { get; init; }
    public double? MentionThreshold { get; init; }
    public List<AnalyzeAspectResult> Aspects { get; init; } = [];
}

public sealed class AnalyzeAspectResult
{
    public required string Name { get; init; }
    public required string Sentiment { get; init; }
    public double? MentionProbability { get; init; }
    public double? SentimentProbability { get; init; }
}

public sealed class AnalyzePageViewModel
{
    public string ReviewText { get; init; } = "";
    public string Brand { get; init; } = "";
    public string Campaign { get; init; } = "";
    public AnalyzeResult? Result { get; init; }
    public BatchAnalyzeResult? BatchResult { get; init; }
    public List<string> Brands { get; init; } = [];
    public List<string> Campaigns { get; init; } = [];
    public DatasetSnapshot? UploadedSnapshot { get; init; }
    public List<ReviewRecord> UploadedPreviewRows { get; init; } = [];
    public string UploadMessage { get; init; } = "";
    public string UploadError { get; init; } = "";
}

public sealed class BatchAnalyzeResult
{
    public required string FileName { get; init; }
    public int TotalRows { get; init; }
    public bool UsedModelApi { get; init; }
    public string AnalysisSource { get; init; } = "CSV label summary";
    public required SentimentSummary OverallSentiment { get; init; }
    public List<AspectSummary> Aspects { get; init; } = [];
}

public sealed class DatasetPageViewModel
{
    public required DatasetSnapshot Snapshot { get; init; }
    public List<ReviewRecord> Records { get; init; } = [];
    public string Search { get; init; } = "";
    public string Sentiment { get; init; } = "";
    public string Brand { get; init; } = "";
    public string UploadMessage { get; init; } = "";
    public string UploadError { get; init; } = "";
}
