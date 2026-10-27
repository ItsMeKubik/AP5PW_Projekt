using Microsoft.EntityFrameworkCore;
using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;
using Utulek.Infrastructure.Database;

namespace Utulek.Infrastructure.Repository
{
    public class AdoptionRepository : Repository<Adoption>, IAdoptionRepository
    {
        public AdoptionRepository(UtulekDbContext context) : base(context)
        {
        }

        public Adoption? GetAdoptionWithDetails(int id)
        {
            return _context.Adoptions
            .Include(a => a.Animal)
            .Include(a => a.User)
            .FirstOrDefault(a => a.Id == id);
        }

        public IEnumerable<Adoption> GetAdoptionsByUser(int userId)
        {
            return _context.Adoptions
                .Include(a => a.Animal)
                .Where(a => a.UserId == userId)
                .ToList();
        }

        public int GetAdoptedAnimalsCountThisMonth()
        {
            return _context.Adoptions
            .Where(a => (a.StartDate.Month == DateTime.Now.Month) && (a.StartDate.Year == DateTime.Now.Year))
            .Count();
        }

    }
}