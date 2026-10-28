using System.Collections.Generic;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Application.Implementation
{
    public class AnimalService : IAnimalService
    {
        private readonly IAnimalRepository _animalRepository;

        public AnimalService(IAnimalRepository animalRepository)
        {
            _animalRepository = animalRepository;
        }

        public IEnumerable<Animal> GetAllAnimals(string? includeProperties = null)
        {
            return _animalRepository.GetAll(includeProperties);
        }

        public Animal? GetAnimalById(int id)
        {
            return _animalRepository.GetById(id);
        }

        public void AddAnimal(Animal animal)
        {
            _animalRepository.Add(animal);
        }

        public void UpdateAnimal(Animal animal)
        {
            _animalRepository.Update(animal);
        }

        public void DeleteAnimal(int id)
        {
            _animalRepository.Delete(id);
        }

        public IEnumerable<Animal> GetAnimalsByCategory(int categoryId)
        {
            return _animalRepository.GetAnimalsByCategory(categoryId);
        }

        public IEnumerable<Animal> SearchAnimalsByName(string name)
        {
            return _animalRepository.SearchAnimalsByName(name);
        }

        public IEnumerable<Animal> FilterAnimalsByAge(int age)
        {
            return _animalRepository.FilterAnimalsByAge(age);
        }

        public IEnumerable<Animal> GetAnimalsByState(AnimalState state)
        {
            return _animalRepository.GetAnimalsByState(state);
        }
    }
}