using System.Collections.Generic;
using System.Linq;
using Utulek.Application.Interfaces;
using Utulek.Domain.Entities;
using Utulek.Infrastructure.Repositories; // Namespace vašeho repozitáře

namespace Utulek.Application.Services
{
    public class AnimalService : IAnimalService
    {
        // Soukromá proměnná pro uložení repozitáře
        private readonly IRepository<Animal> _animalRepository;

        // Konstruktor: Systém sem automaticky dodá správný repozitář
        public AnimalService(IRepository<Animal> animalRepository)
        {
            _animalRepository = animalRepository;
        }

        // --- 1. JEDNODUCHÉ METODY (Pouze předání z repozitáře) ---
        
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

        // --- 2. METODY S BYZNYS LOGIKOU (Filtrování a úpravy) ---
        
        public IEnumerable<Animal> GetAnimalsByCategory(int categoryId)
        {
            // Tady služba dělá reálnou práci: vytáhne vše a vyfiltruje to
            return _animalRepository.GetAll()
                                    .Where(a => a.AnimalCategoryId == categoryId);
        }

        public void ChangeAnimalState(int id, AnimalState newState)
        {
            // 1. Najdeme zvíře
            var animal = _animalRepository.GetById(id);
            if (animal != null)
            {
                // 2. Změníme stav
                animal.State = newState;
                // 3. Uložíme změny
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