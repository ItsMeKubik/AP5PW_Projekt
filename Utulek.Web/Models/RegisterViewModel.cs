using System;
using System.ComponentModel.DataAnnotations;
using Utulek.Web.Attributes; 

namespace Utulek.Web.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Uživatelské jméno je povinné.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Email je povinný.")]
        [EmailAddress(ErrorMessage = "Neplatný formát emailu.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Heslo je povinné.")]
        [StrongPassword] 
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Jméno je povinné.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Příjmení je povinné.")]
        public string LastName { get; set; } = null!;

        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        [PastDate(ErrorMessage = "Datum narození nemůže být v budoucnosti.")] 
        public DateTime? BirthDate { get; set; }
    }
}