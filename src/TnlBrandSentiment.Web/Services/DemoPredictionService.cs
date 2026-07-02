using TnlBrandSentiment.Web.Models;

namespace TnlBrandSentiment.Web.Services;

public static class DemoPredictionService
{
    public static AnalyzeResult Analyze(string text)
    {
        var value = text.ToLowerInvariant();
        var overall = ContainsAny(value, "bad", "misleading", "confusing", "scam", "disappointed", "worst", "cap") ? "Negative"
            : ContainsAny(value, "good", "great", "useful", "easy", "love", "best", "helpful") ? "Positive" : "Neutral";
        return new AnalyzeResult
        {
            IsDemo = true,
            OverallSentiment = overall,
            Aspects =
            [
                new() { Name = "Promo", Sentiment = ContainsAny(value, "cashback", "voucher", "discount", "shipping", "reward", "promo") ? overall : "Not Mentioned" },
                new() { Name = "Payment", Sentiment = ContainsAny(value, "pay", "card", "wallet", "bank", "credited") ? overall : "Not Mentioned" },
                new() { Name = "Experience", Sentiment = ContainsAny(value, "use", "easy", "app", "service", "experience", "support") ? overall : "Not Mentioned" }
            ]
        };
    }

    private static bool ContainsAny(string text, params string[] words) => words.Any(text.Contains);
}
