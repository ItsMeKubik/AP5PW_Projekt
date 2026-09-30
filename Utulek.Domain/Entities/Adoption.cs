using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Utulek.Domain.Entities.Interfaces;

namespace Utulek.Domain.Entities
{
    [Table(nameof(Adoption))]
    public class Adoption : Entity<int>
    {
        [Required]
        public DateTime StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
        
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        public IUser<int>? User { get; set; }

        [ForeignKey(nameof(Animal))]
        public int AnimalId { get; set; }

        public Animal? Animal { get; set; }
    }
}