using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Abstraction
{
    public interface IAnimalService
    {
        IEnumerable<Animal> GetAllAnimals(); 
        Animal? GetAnimalById(int id); 
        IEnumerable<Animal> GetAnimalsByCategory(int categoryId); 
        IEnumerable<Animal> SearchAnimalsByName(string searchTerm);
        void AddAnimal(Animal animal);
        void UpdateAnimal(Animal animal);
        void DeleteAnimal(int id);
        void ChangeAnimalState(int id, AnimalState newState);
    }
}