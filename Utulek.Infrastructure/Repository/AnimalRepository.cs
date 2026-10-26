using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using Utulek.Infrastructure.Database;

namespace Utulek.Infrastructure.Repository
{
    public class AnimalRepository : Repository<Animal>, IAnimalRepository
    {
        public AnimalRepository(UtulekDbContext context) : base(context)
        {
        }

        public IEnumerable<Animal> GetAnimalsByCategory(int categoryId)
        {
            return _context.Animals
                .Include(a => a.AnimalCategory)
                .Where(a => a.AnimalCategoryId == categoryId)
                .ToList();
        }
    }
}