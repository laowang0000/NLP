namespace BrandPulseRazor.Models;

public sealed record LabelCount(string Label, int Count);

public sealed record AspectSummary(
    string Aspect,
    int Positive,
    int Neutral,
    int Negative,
    int NotMentioned)
{
    public int Mentioned => Positive + Neutral + Negative;
    public int Total => Mentioned + NotMentioned;
    public double MentionRate => Total == 0 ? 0 : Mentioned * 100.0 / Total;
}

public sealed record DatasetOverview(
    int TotalRows,
    IReadOnlyList<LabelCount> OverallCounts,
    IReadOnlyList<AspectSummary> AspectSummaries,
    int AllAspectsNotMentioned,
    int ShortReviewCount,
    int UniqueBrandCount,
    int UniqueCampaignCount);

public sealed record ApiHealth(bool Online, string Message);

public sealed record PredictionRow(string Label, string Prediction, double Confidence);

public sealed record ModelPrediction(
    string Review,
    string OverallSentiment,
    double OverallConfidence,
    double MentionThreshold,
    string Promo,
    double PromoMentionProbability,
    double PromoSentimentProbability,
    string Payment,
    double PaymentMentionProbability,
    double PaymentSentimentProbability,
    string Experience,
    double ExperienceMentionProbability,
    double ExperienceSentimentProbability)
{
    public IReadOnlyList<PredictionRow> ToRows() =>
    [
        new("Overall", OverallSentiment, OverallConfidence),
        new("Promo", Promo, PromoSentimentProbability),
        new("Payment", Payment, PaymentSentimentProbability),
        new("Experience", Experience, ExperienceSentimentProbability)
    ];
}
