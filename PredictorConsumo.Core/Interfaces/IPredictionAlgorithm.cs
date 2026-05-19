using PredictorConsumo.Core.DTOs;
using PredictorConsumo.Core.Enums;

namespace PredictorConsumo.Core.Interfaces
{
    public interface IPredictionAlgorithm
    {
        PredictionMode Mode { get; }
        PredictionResultDto Predict(PredictionRequestDto request);
    }
}