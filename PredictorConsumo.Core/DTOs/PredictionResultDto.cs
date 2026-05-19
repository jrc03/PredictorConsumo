using PredictorConsumo.Core.Enums;

namespace PredictorConsumo.Core.DTOs
{
    public class PredictionResultDto
    {
        // Every mode can populate these base properties
        public decimal PredictedConsumption { get; set; }
        public MarketTrend Trend { get; set; }
        public string Message { get; set; } = string.Empty;

        // --- Mode-Specific Extra Data ---

        // Used by SMA (holds the calculated average)
        public decimal? CalculatedAverage { get; set; }

        // Used by Linear Regression (holds the 'm' slope value)
        public decimal? Slope { get; set; }

        // Used by Percentage Variation (holds month-to-month variations and general average)
        public Dictionary<int, decimal?>? MonthlyVariations { get; set; }
        public decimal? GeneralAverageVariation { get; set; }

        // Used by Trend Detection
        public int? TotalIncreases { get; set; }
        public int? TotalDecreases { get; set; }
        public int? TotalStableMonths { get; set; }
    }
}