using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Utulek.Domain.Entities.Interfaces;

namespace Utulek.Domain.Entities
{
    [Table(nameof(Animal))]
    public class Animal : Entity<int>
    {
        [Required]
        [MaxLength(50)]
        public required string Name {get;set;}
        public required AnimalGender Gender {get;set;}
        
        [Required]
        public required int Age {get;set;}

        [Required]
        public required AnimalState State {get;set;}

        [MaxLength(250)]
        public string? Description {get;set;}

        public required AnimalType Type {get;set;}

    }
}


