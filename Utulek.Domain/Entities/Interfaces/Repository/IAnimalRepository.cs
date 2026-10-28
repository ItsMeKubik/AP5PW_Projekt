using System.Collections.Generic;

namespace Utulek.Domain.Entities.Interfaces.Repository;

public interface IAnimalRepository : IRepository<Animal>
{
    IEnumerable<Animal> GetAnimalsByCategory(int categoryId);
    IEnumerable<Animal> SearchAnimalsByName(string name);
    IEnumerable<Animal> FilterAnimalsByAge(int age);
    IEnumerable<Animal> GetAnimalsByState(AnimalState state);
    IEnumerable<Animal> GetFilteredAnimals(AnimalState? state, int? ageFilter);

}