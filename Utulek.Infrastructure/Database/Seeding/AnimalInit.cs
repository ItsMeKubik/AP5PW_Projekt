using Utulek.Domain.Entities;

namespace Utulek.Infrastructure
{
    internal class AnimalInit
    {
        public IList<Animal> GetAnimals()
        {
            IList<Animal> animals = new List<Animal>();

            animals.Add(new Animal()
            {
                Id = 1,
                Name = "Vilíček",
                Gender = AnimalGender.Male,
                Age = 4,
                State = AnimalState.Adopted,
                Description = "Distinguished gentleman",
                AnimalCategoryId = 1,
                NumberOfAdoptees = 1 
            });

            animals.Add(new Animal()
            {
                Id = 2,
                Name = "Minda",
                Gender = AnimalGender.Female,
                Age = 1,
                State = AnimalState.ForAdoption,
                Description = "The Devil himself",
                AnimalCategoryId = 1,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 3,
                Name = "Karel",
                Gender = AnimalGender.Male,
                Age = 5,
                State = AnimalState.Departed,
                Description = "Umí mluvit",
                AnimalCategoryId = 3,
                NumberOfAdoptees = 2
            });

            animals.Add(new Animal()
            {
                Id = 4,
                Name = "Božena",
                Gender = AnimalGender.Female,
                Age = 4,
                State = AnimalState.ForAdoption,
                Description = "Spí 20 hodin denně",
                AnimalCategoryId = 4,
                NumberOfAdoptees = 0
            });

            return animals;
        }
    } 
}