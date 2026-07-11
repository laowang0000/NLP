namespace BrandPulseRazor.Models;

public sealed record CampaignReview
{
    public string Id { get; init; } = "";
    public string Review { get; init; } = "";
    public string Brand { get; init; } = "";
    public string Campaign { get; init; } = "";
    public string OverallSentiment { get; init; } = "";
    public string Promo { get; init; } = "";
    public string Payment { get; init; } = "";
    public string Experience { get; init; } = "";
}
