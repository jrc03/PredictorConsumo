using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PredictorConsumo.Core.DTOs
{
    public class PredictionRequestDto
    {
        public decimal[] MonthlyConsumptions { get; set; } = new decimal[12];


    }
}