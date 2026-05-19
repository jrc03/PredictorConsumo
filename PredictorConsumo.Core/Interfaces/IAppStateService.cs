using PredictorConsumo.Core.Enums;

namespace PredictorConsumo.Core.Interfaces
{
    public interface IAppStateService
    {
        // Keeps track of the currently active prediction mode chosen by the user
        PredictionMode CurrentMode { get; set; }
    }
}