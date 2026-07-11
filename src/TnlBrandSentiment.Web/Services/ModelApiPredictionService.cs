using System.Net.Http.Json;
using System.Text.Json.Serialization;
using TnlBrandSentiment.Web.Models;

namespace TnlBrandSentiment.Web.Services;

public sealed class ModelApiPredictionService(HttpClient httpClient, IConfiguration configuration)
{
    private readonly string _baseUrl = configuration["ModelApi:BaseUrl"] ?? "http://127.0.0.1:8000";

    public async Task<bool> IsOnlineAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.GetAsync($"{_baseUrl.TrimEnd('/')}/health", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<AnalyzeResult> AnalyzeAsync(string review, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            $"{_baseUrl.TrimEnd('/')}/predict",
            new PredictRequest(review),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<PredictResponse>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Model API returned an empty response.");

        return new AnalyzeResult
        {
            IsDemo = false,
            OverallSentiment = dto.OverallSentiment,
            OverallConfidence = dto.OverallConfidence,
            MentionThreshold = dto.MentionThreshold,
            Aspects =
            [
                new()
                {
                    Name = "Promo",
                    Sentiment = dto.Promo,
                    MentionProbability = dto.PromoMentionProbability,
                    SentimentProbability = dto.PromoSentimentProbability
                },
                new()
                {
                    Name = "Payment",
                    Sentiment = dto.Payment,
                    MentionProbability = dto.PaymentMentionProbability,
                    SentimentProbability = dto.PaymentSentimentProbability
                },
                new()
                {
                    Name = "Experience",
                    Sentiment = dto.Experience,
                    MentionProbability = dto.ExperienceMentionProbability,
                    SentimentProbability = dto.ExperienceSentimentProbability
                }
            ]
        };
    }

    private sealed record PredictRequest([property: JsonPropertyName("review")] string Review);

    private sealed record PredictResponse(
        [property: JsonPropertyName("overall_sentiment")] string OverallSentiment,
        [property: JsonPropertyName("overall_confidence")] double OverallConfidence,
        [property: JsonPropertyName("mention_threshold")] double MentionThreshold,
        [property: JsonPropertyName("Promo")] string Promo,
        [property: JsonPropertyName("Promo_mention_probability")] double PromoMentionProbability,
        [property: JsonPropertyName("Promo_sentiment_probability")] double PromoSentimentProbability,
        [property: JsonPropertyName("Payment")] string Payment,
        [property: JsonPropertyName("Payment_mention_probability")] double PaymentMentionProbability,
        [property: JsonPropertyName("Payment_sentiment_probability")] double PaymentSentimentProbability,
        [property: JsonPropertyName("Experience")] string Experience,
        [property: JsonPropertyName("Experience_mention_probability")] double ExperienceMentionProbability,
        [property: JsonPropertyName("Experience_sentiment_probability")] double ExperienceSentimentProbability);
}
