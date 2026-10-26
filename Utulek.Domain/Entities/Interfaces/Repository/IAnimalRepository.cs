using System.Collections.Generic;

namespace Utulek.Domain.Entities.Interfaces.Repository;

public interface IAnimalRepository : IRepository<Animal>
{
    IEnumerable<Animal> GetAnimalsByCategory(int categoryId);
}