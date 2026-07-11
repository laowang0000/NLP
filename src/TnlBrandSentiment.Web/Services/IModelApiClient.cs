using BrandPulseRazor.Models;

namespace BrandPulseRazor.Services;

public interface IModelApiClient
{
    Task<ApiHealth> CheckHealthAsync(CancellationToken cancellationToken = default);
    Task<ModelPrediction?> PredictAsync(string review, CancellationToken cancellationToken = default);
}
