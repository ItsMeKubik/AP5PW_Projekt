using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Utulek.Domain.Entities
{

    [Table(nameof(Payment))]
    public class Payment : Entity<int>
    {
        [Required]
        public double Price { get; set; }
        
        [Required]
        public DateTime PaymentDate { get; set; }
        
        [Required]
        public PaymentState State { get; set; }

        [ForeignKey(nameof(Adoption))]
        public int AdoptionId { get; set; }

        public Adoption? Adoption { get; set; }
    }
}