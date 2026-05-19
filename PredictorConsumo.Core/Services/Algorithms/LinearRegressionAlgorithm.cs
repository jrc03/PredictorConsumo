using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PredictorConsumo.Core.DTOs;
using PredictorConsumo.Core.Enums;
using PredictorConsumo.Core.Interfaces;

namespace PredictorConsumo.Core.Services.Algorithms
{
    public class LinearRegressionAlgorithm : IPredictionAlgorithm
    {
        public PredictionMode Mode => PredictionMode.LinearRegression;

        public PredictionResultDto Predict(PredictionRequestDto request)
        {
            var data = request.MonthlyConsumptions;
            int n = data.Length;
            // To calculate linear regression (y = mx + b)
            // x varies from 1 to 12 (months)
            // y is the consumption value
            decimal sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;

            for (int i = 0; i < n; i++)
            {
                decimal x = i + 1; // month number (1 to 12)
                decimal y = data[i]; // consumption for that month

                sumX += x;
                sumY += y;
                sumXY += (x * y);
                sumX2 += (x * x);
            }

            // Slope (m) = (n * Sum(XY) - Sum(X) * Sum(Y)) / (n * Sum(X^2) - (Sum(X))^2)
            decimal numerator = (n * sumXY) - (sumX * sumY);
            decimal denominator = (n * sumX2) - (sumX * sumX);

            // avoid division by zero
            decimal slopeM = denominator == 0 ? 0 : numerator / denominator; // m

            decimal interceptB = (sumY - slopeM * sumX) / n; // b
            decimal predictedY = (slopeM * 13) + interceptB; // predict for month 13

            MarketTrend trend;
            if (slopeM > 0)
                trend = MarketTrend.Bullish;
            else if (slopeM < 0)
                trend = MarketTrend.Bearish;
            else
                trend = MarketTrend.Stable;

            return new PredictionResultDto
            {
                PredictedConsumption = Math.Round(predictedY, 2),
                Trend = trend,
                Message = "Calculated using Linear Regression based on the 12 months of data.",
                Slope = Math.Round(slopeM, 4)
            };
        }
    }
}