using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace PredictorConsumo.Web.Validation
{
    public class MonthlyInputValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string[] inputs)
                return new ValidationResult("Formato de datos inválido.");

            if (inputs.Length != 12)
                return new ValidationResult("Debe proporcionar exactamente 12 meses de información.");

            foreach (var input in inputs)
            {
                if (string.IsNullOrWhiteSpace(input))
                    return new ValidationResult("Ningún mes puede estar vacío.");

                // Try parse ignoring any UI commas/periods culture issues
                if (!decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal number))
                    return new ValidationResult($"El valor '{input}' no es un número válido.");

                if (number < 0)
                    return new ValidationResult("El consumo no puede tener valores negativos.");
            }

            return ValidationResult.Success;
        }
    }
}