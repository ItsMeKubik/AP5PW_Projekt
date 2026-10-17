using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Versioning;
using Utulek.Domain.Entities.Interfaces;

namespace Utulek.Domain.Entities
{
    [Table(nameof(Animal))]
    public class Animal : Entity<int>
    {
        [Required]
        [MaxLength(50)]
        public required string Name {get;set;}

        [Required]
        public required AnimalGender Gender {get;set;}
        
        [Required]
        public required int Age {get;set;}

        [Required]
        public required AnimalState State {get;set;}

        [MaxLength(250)]
        public string? Description {get;set;}

        [Required]
        public required int NumberOfAdoptees { get; set; }

        [ForeignKey(nameof(AnimalCategory))]
        public required int AnimalCategoryId { get; set; }

        public AnimalCategory? AnimalCategory {get; set;}

    }
}


