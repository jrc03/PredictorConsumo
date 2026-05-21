using System;
using PredictorConsumo.Core.DTOs;
using PredictorConsumo.Core.Services.Algorithms;

namespace PredictorConsumo.Core
{
    public static class AlgorithmTest
    {
        public static void RunTests()
        {
            // 1. Arrange: Set up your mock input data (Dataset 1)
            var mockInput = new PredictionRequestDto
            {
                MonthlyConsumptions = [150, 160, 175, 170, 185, 190, 200, 215, 210, 225, 230, 240]
            };

            // 2. Act: Instantiate the service and run the calculation directly
            var algorithm = new PercentageVariationAlgorithm();
            PredictionResultDto result = algorithm.Predict(mockInput);

            // 3. Assert: Check if the background math matches reality
            Console.WriteLine("====== TEST RESULTS ======");
            Console.WriteLine($"Expected Consumption: ~249.77 | Actual: {result.PredictedConsumption}");
            Console.WriteLine($"Expected Variation: +4.07%    | Actual: {result.GeneralAverageVariation}%");
            Console.WriteLine($"Expected Trend: Bullish        | Actual: {result.Trend}");

            // Verification check
            
            if (result.GeneralAverageVariation == 4.44m)
            {
                Console.WriteLine("✅TEST PASSED: Math is airtight!");
            }
            else
            {
                Console.WriteLine("❌ TEST FAILED: There is a bug in the loop formulas.");
            }
        }
    }
}