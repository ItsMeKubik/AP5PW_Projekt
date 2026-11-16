using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Utulek.Web.Attributes
{
    public class FutureExpirationDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var expiration = value as string;

            if (string.IsNullOrWhiteSpace(expiration))
                return new ValidationResult("Platnost karty je povinná.");

            // Kontrola formátu MM/YY nebo MM/YYYY
            if (!Regex.IsMatch(expiration, @"^(0[1-9]|1[0-2])\/([0-9]{2})$"))
            {
                return new ValidationResult("Zadejte platnost ve formátu MM/RR (např. 12/28).");
            }

            var parts = expiration.Split('/');
            var month = int.Parse(parts[0]);
            var year = int.Parse("20" + parts[1]); // Předpokládáme roky 2000+

            var lastDayOfMonth = DateTime.DaysInMonth(year, month);
            var expirationDate = new DateTime(year, month, lastDayOfMonth);

            if (expirationDate < DateTime.Today)
            {
                return new ValidationResult(ErrorMessage ?? "Tato platební karta již expirovala.");
            }

            return ValidationResult.Success;
        }
    }
}