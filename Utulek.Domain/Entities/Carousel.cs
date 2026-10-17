using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Utulek.Domain.Entities
{
    public class Carousel : Entity<int>
    {
        [Required]
        [MaxLength(255)]
        public required string ImageSrc { get; set; } 
        
        public required string ImageAlt { get; set; }
        [MaxLength(50)]
        public string? Title { get; set; } 
        
        [ForeignKey(nameof(Animal))]
        public int? AnimalId { get; set; }
        public Animal? Animal { get; set; }
    }

}
