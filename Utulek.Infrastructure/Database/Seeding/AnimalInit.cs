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
                Type = AnimalType.Cat
            });

            animals.Add(new Animal()
            {
                Id = 2,
                Name = "Minda",
                Gender = AnimalGender.Female,
                Age = 1,
                State = AnimalState.ForAdoption,
                Description = "The Devil himself",
                Type = AnimalType.Cat
            });

            return animals;
        }
    } 
}


