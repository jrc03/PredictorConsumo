using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PredictorConsumo.Core.DTOs;
using PredictorConsumo.Web.Validation;

namespace PredictorConsumo.Web.ViewModels
{
    public class HomeIndexViewModel
    {
        [MonthlyInputValidation(ErrorMessage = "Por favor ingrese los 12 valores de consumo mensual.")]
        public string[] MonthlyConsumption { get; set; } = new string[12];

        public PredictionResultDto? Result { get; set; }

        public string ActiveModeDisplay { get; set; } = "Simple Moving Average"; // Default display value for the active mode when the app starts

    }
}
