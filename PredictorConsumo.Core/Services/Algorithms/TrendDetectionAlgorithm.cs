using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PredictorConsumo.Core.DTOs;
using PredictorConsumo.Core.Enums;
using PredictorConsumo.Core.Interfaces;

namespace PredictorConsumo.Core.Services.Algorithms
{
    public class TrendDetectionAlgorithm : IPredictionAlgorithm
    {
        public PredictionMode Mode => PredictionMode.TrendDetection;

        public PredictionResultDto Predict(PredictionRequestDto request)
        {
            var data = request.MonthlyConsumptions;

            int increases = 0, decreases = 0, stable = 0;

            for (int i = 1; i < data.Length; i++)
            {
                decimal previous = data[i - 1];
                decimal current = data[i];

                if (current > previous)
                    increases++;
                else if (current < previous)
                    decreases++;
                else
                    stable++;
            }

            MarketTrend trend;
            string message;

            if (increases > decreases && increases > stable)
            {
                trend = MarketTrend.Bullish;
                message = "General bullish trend determined by a majority of increases.";
            }
            else if (decreases > increases && decreases > stable)
            {
                trend = MarketTrend.Bearish;
                message = "General bearish trend determined by a majority of decreases.";
            }
            else if (stable > increases && stable > decreases)
            {
                trend = MarketTrend.Stable;
                message = "General stable consumption determined by a majority of periods with no variation.";
            }
            else
            {
                // Graceful handling of technical ties in the UI
                trend = MarketTrend.Stable;
                message = "Trend considered stable due to a tie in consumption behavior.";
            }

            decimal predictedY = data[^1];

            return new PredictionResultDto
            {
                PredictedConsumption = predictedY,
                Trend = trend,
                TotalIncreases = increases,
                TotalDecreases = decreases,
                TotalStableMonths = stable,
                Message = message
            };
        }
    }
}