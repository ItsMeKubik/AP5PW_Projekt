using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Utulek.Domain.Entities
{
    public class Carousel : Entity<int>
    {
        [Required]
        [MaxLength(255)]
        public required string ImageSrc { get; set; }   // Zde bude text např. "/images/minda_slider.jpg"
        public required string ImageAlt { get; set; }
        [MaxLength(50)]
        public string? Title { get; set; } // Nadpis, který může svítit přes fotku
        
        // Vazba na konkrétní zvíře (nullable, aby šlo přidat i obecný banner bez zvířete)
        [ForeignKey(nameof(Animal))]
        public int? AnimalId { get; set; }
        public Animal? Animal { get; set; }
    }

}
