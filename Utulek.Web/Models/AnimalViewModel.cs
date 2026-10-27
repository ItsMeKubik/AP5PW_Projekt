using Utulek.Domain.Entities;

namespace Utulek.Web.Models
{
    public class AnimalViewModel
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        
        // Zde záleží, jestli používáte Enum nebo string. 
        // Podle vašeho screenshotu to vypadá, že jste zachoval Enumy.
        public required string Gender { get; set; }
        public int Age { get; set; }
        public string? Description { get; set; }
        public required string State { get; set; }
        
        public required string CategoryName { get; set; } 
        public required string DisplayName { get; set; }
        public required string Introduction { get; set; }
        
        public string? ImageSrc { get; set; }
        public string StatusText { get; set; } = string.Empty;
    }
}