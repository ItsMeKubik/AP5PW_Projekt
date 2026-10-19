using Utulek.Domain.Entities;

namespace Utulek.Infrastructure
{
    internal class AnimalCategoryInit
    {
        public IList<AnimalCategory> GetAnimalCategories()
        {
            return new List<AnimalCategory>
            {
                new AnimalCategory()
                {
                    Id = 1,
                    AnimalType = AnimalType.Cat,
                },
                new AnimalCategory()
                {
                    Id = 2,
                    AnimalType = AnimalType.Dog,
                },
                new AnimalCategory()
                {
                    Id = 3,
                    AnimalType = AnimalType.Parrot,
                },
                new AnimalCategory()
                {
                    Id = 4,
                    AnimalType = AnimalType.Hamster,
                }
            };
        }
    } 
}