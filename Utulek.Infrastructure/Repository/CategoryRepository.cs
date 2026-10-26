using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;
using Utulek.Infrastructure.Database;

namespace Utulek.Infrastructure.Repository
{
    public class CategoryRepository : Repository<AnimalCategory>, ICategoryRepository
    {
        public CategoryRepository(UtulekDbContext context) : base(context)
        {
        }
    }
}