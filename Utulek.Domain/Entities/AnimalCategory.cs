using System;
using System.ComponentModel.DataAnnotations;

namespace Utulek.Domain.Entities
{
    public class AnimalCategory : Entity<int>
    {
        [Required]
        public required AnimalType AnimalType { get; set; }

        public string? Breed { get; set;}

        public ICollection<Animal>? Animals { get; set; }
    }
}


