using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Abstraction;

public interface IAnimalService
{
    IEnumerable<Animal> GetAllAnimals(string? includeProperties = null);
    Animal? GetAnimalById(int id);
    void AddAnimal(Animal animal);
    void UpdateAnimal(Animal animal);
    void DeleteAnimal(int id);
    IEnumerable<Animal> GetAnimalsByCategory(int categoryId);
    IEnumerable<Animal> SearchAnimalsByName(string name);
    IEnumerable<Animal> FilterAnimalsByAge(int age);
    IEnumerable<Animal> GetAnimalsByState(AnimalState state);

}