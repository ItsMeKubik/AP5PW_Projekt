using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Utulek.Web.Attributes
{
    public class StrongPasswordAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var password = value as string;

            if (string.IsNullOrEmpty(password))
            {
                return new ValidationResult("Pole pro heslo nesmí být prázdné.");
            }

            if (password.Length < 8)
            {
                return new ValidationResult("Heslo musí obsahovat alespoň 8 znaků.");
            }

            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                return new ValidationResult("Heslo musí obsahovat alespoň jedno velké písmeno.");
            }

            if (!Regex.IsMatch(password, @"[0-9]"))
            {
                return new ValidationResult("Heslo musí obsahovat alespoň jednu číslici.");
            }

            return ValidationResult.Success;
        }
    }
}