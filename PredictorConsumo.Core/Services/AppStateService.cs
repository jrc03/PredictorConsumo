using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PredictorConsumo.Core.Enums;
using PredictorConsumo.Core.Interfaces;

namespace PredictorConsumo.Core.Services
{
    public class AppStateService : IAppStateService
    {
        public PredictionMode CurrentMode {get; set;} = PredictionMode.SimpleMovingAverage; // Default mode when app starts
    }
}