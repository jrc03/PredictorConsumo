using PredictorConsumo.Core.DTOs;
using PredictorConsumo.Core.Enums;
using PredictorConsumo.Core.Interfaces;

namespace PredictorConsumo.Core.Services.Algorithms
{
    public class SmaAlgorithm : IPredictionAlgorithm
    {
        public PredictionMode Mode => PredictionMode.SimpleMovingAverage;

        public PredictionResultDto Predict(PredictionRequestDto request)
        {
            var data = request.MonthlyConsumptions;
            // higher than 12th month -> Bullish
            // lower -> Bearish
            // equal -> Stable
            decimal sumOfLastMonths = data[9] + data[10] + data[11];
            decimal average = sumOfLastMonths / 3;

            var month12Value = data[11];
            MarketTrend trend;

            if (average > month12Value)
                trend = MarketTrend.Bullish;
            else if (average < month12Value)
                trend = MarketTrend.Bearish;
            else
                trend = MarketTrend.Stable;

            return new PredictionResultDto
            {
                PredictedConsumption = average,
                Trend = trend,
                CalculatedAverage = average,
                Message = "Calculated using Simple Moving Average of the last 3 months."
            };
        }
    }
}