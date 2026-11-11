using System;
using System.ComponentModel.DataAnnotations;

namespace Utulek.Web.Attributes
{
    public class PastDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (value is DateTime dateValue)
            {
                if (dateValue.Date > DateTime.Today)
                {
                    return new ValidationResult(ErrorMessage ?? "Datum narození nemůže být v budoucnosti.");
                }
            }
            else
            {
                return new ValidationResult("Neplatný formát data.");
            }

            return ValidationResult.Success;
        }
    }
}