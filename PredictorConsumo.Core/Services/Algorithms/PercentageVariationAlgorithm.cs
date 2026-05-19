using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PredictorConsumo.Core.DTOs;
using PredictorConsumo.Core.Enums;
using PredictorConsumo.Core.Interfaces;

namespace PredictorConsumo.Core.Services.Algorithms
{
    public class PercentageVariationAlgorithm : IPredictionAlgorithm
    {
        public PredictionMode Mode => PredictionMode.PercentageVariation;

        public PredictionResultDto Predict(PredictionRequestDto request)
        {
            var data = request.MonthlyConsumptions;
            var variations = new Dictionary<int, decimal?>();
            decimal sumOfVariations = 0;
            int calculatedPairsCount = 0;

            for (int i = 1; i < data.Length; i++)
            {
                decimal previous = data[i - 1];
                decimal current = data[i];

                if (previous != 0)
                {
                    decimal variation = ((current - previous) / previous) * 100m;
                    variations.Add(i + 1, variation); // Key is the month index (2, 3, etc.)
                    sumOfVariations += variation;
                    calculatedPairsCount++;
                }
                else
                {
                    variations.Add(i + 1, null); // Null means variation cannot be calculated
                }
            }
            decimal averageVariation = calculatedPairsCount > 0 ? sumOfVariations / calculatedPairsCount : 0;
            MarketTrend trend; 
            string message; // Empty, as the UI handles it based on the enum

            if (averageVariation > 1m) // Greater than 1%
            {
                trend = MarketTrend.Bullish; // Bullish
                message = "The general consumption is increasing.";
            }
            else if (averageVariation < -1m) // Less than -1%
            {
                trend = MarketTrend.Bearish; // Bearish
                message = "The general consumption is decreasing.";
            }
            else // Between -1% and 1%
            {
                trend = MarketTrend.Stable; // Stable
                message = "The general consumption remains stable.";
            }

            decimal lastMonthConsumption = data.Last();
            decimal predictedConsumption = lastMonthConsumption * (1 + (averageVariation / 100m));

            return new PredictionResultDto
            {
                PredictedConsumption = Math.Round(predictedConsumption, 2),
                Trend = trend,
                MonthlyVariations = variations,
                GeneralAverageVariation = Math.Round(averageVariation, 2),
                Message = message
            };

        }
    }
}