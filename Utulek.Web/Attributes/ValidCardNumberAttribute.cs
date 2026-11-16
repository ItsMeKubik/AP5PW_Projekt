using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Utulek.Web.Attributes
{
    public class ValidCardNumberAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var cardNumber = value as string;

            if (string.IsNullOrWhiteSpace(cardNumber))
                return new ValidationResult("Číslo karty je povinné.");

            cardNumber = cardNumber.Replace(" ", "");

            if (cardNumber.Length != 16 || !cardNumber.All(char.IsDigit))
            {
                return new ValidationResult(ErrorMessage ?? "Číslo karty musí obsahovat přesně 16 číslic.");
            }

            return ValidationResult.Success;
        }
    }
}