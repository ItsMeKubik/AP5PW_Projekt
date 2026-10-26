using System;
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

        public IEnumerable<Animal> GetAllAnimals()
        {
            return _animalRepository.GetAll();
        }

        public Animal? GetAnimalById(int id)
        {
            return _animalRepository.GetById(id);
        }

        public void AddAnimal(Animal animal)
        {
            _animalRepository.Add(animal);
        }

        public IEnumerable<Animal> GetAnimalsByCategory(int categoryId)
        {
            return _animalRepository.GetAnimalsByCategory(categoryId);
        }

        public void ChangeAnimalState(int id, AnimalState newState)
        {
            var animal = _animalRepository.GetById(id);
            if (animal != null)
            {
                animal.State = newState;
                _animalRepository.Update(animal);
            }
        }

        public IEnumerable<Animal> SearchAnimalsByName(string searchTerm)
        {
            throw new NotImplementedException();
        }

        public void UpdateAnimal(Animal animal)
        {
            throw new NotImplementedException();
        }

        public void DeleteAnimal(int id)
        {
            throw new NotImplementedException();
        }
    }
}