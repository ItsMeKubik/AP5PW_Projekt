using System.ComponentModel.DataAnnotations;
using Utulek.Domain.Entities.Interfaces;

namespace Utulek.Domain.Entities
{
    public class Animal : Entity<int>
    {
        [Required]
        [MaxLength(50)]
        public required string Name {get;set;}
        public AnimalGender Gender {get;set;}
        
        [Required]
        public int Age {get;set;}

        [Required]
        public AnimalState State {get;set;}

        [MaxLength(250)]
        public string? Description {get;set;}

    }
}


