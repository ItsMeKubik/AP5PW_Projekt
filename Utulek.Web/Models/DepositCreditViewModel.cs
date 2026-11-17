using System.ComponentModel.DataAnnotations;
using Utulek.Web.Attributes;

namespace Utulek.Web.Models
{
    public class DepositCreditViewModel
    {
        [Required(ErrorMessage = "Číslo karty je povinné.")]
        [ValidCardNumber]
        public string CardNumber { get; set; } = null!;

        [Required(ErrorMessage = "Platnost karty je povinná.")]
        [FutureExpirationDate]
        public string ExpirationDate { get; set; } = null!;

        [Required(ErrorMessage = "Zadejte částku k dobití.")]
        [Range(100, 100000, ErrorMessage = "Částka musí být v rozmezí 100 až 100 000 Kč.")]
        public int Amount { get; set; } = 300;
    }
}