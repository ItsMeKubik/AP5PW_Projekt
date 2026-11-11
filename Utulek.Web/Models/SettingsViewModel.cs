using System;
using System.ComponentModel.DataAnnotations;
using Utulek.Web.Attributes;

namespace Utulek.Web.Models
{
    public class SettingsViewModel
    {
        [Required(ErrorMessage = "Jméno nesmí být prázdné.")]
        public string FirstName { get; set; } = null!;
        
        [Required(ErrorMessage = "Příjmení nesmí být prázdné.")]
        public string LastName { get; set; } = null!;

        [DataType(DataType.Date)]
        [PastDate(ErrorMessage = "Zadané datum ještě nenastalo.")]
        public DateTime? BirthDate { get; set; }
    }
}