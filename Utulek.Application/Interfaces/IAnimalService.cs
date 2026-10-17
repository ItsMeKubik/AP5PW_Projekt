using System;
using Utulek.Domain.Entities;
using System.Collections.Generic;

namespace Utulek.Application.Interfaces
{
    public interface IAnimalService
    {
        
        // "Stránka umožní zobrazit seznam zvířat"
        IEnumerable<Animal> GetAllAnimals(); 
        
        // "Stránka umožní zobrazit detaily o zvířeti"
        Animal? GetAnimalById(int id); 
        
        // "Stránka rozdělí zvířata do kategorií"
        IEnumerable<Animal> GetAnimalsByCategory(int categoryId); 
        
        // "Stránka umožní vyhledat zvíře" (např. podle jména)
        IEnumerable<Animal> SearchAnimalsByName(string searchTerm);

        // "Stránka umožní manažerovi přidat nové zvíře"
        void AddAnimal(Animal animal);
        
        // "Stránka umožní manažerovi upravit údaje o zvířeti"
        void UpdateAnimal(Animal animal);
        
        // "Stránka umožní manažerovi odstranit zvíře"
        void DeleteAnimal(int id);
        
        // "Stránka umožní změnit stav zvířete" (např. po adopci)
        void ChangeAnimalState(int id, AnimalState newState);

    }
}


