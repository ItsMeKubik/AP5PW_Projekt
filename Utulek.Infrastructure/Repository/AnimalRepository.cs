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

        public IEnumerable<Animal> SearchAnimalsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new List<Animal>();
            }

            return _context.Animals
                .Where(a => a.Name.Contains(name))
                .ToList();
        }

        public IEnumerable<Animal> FilterAnimalsByAge(int age)
        {
            if(age <= 1 && age >= 0)
            {
                return _context.Animals
                    .Where(a => a.Age <= 1 && a.Age >= 0)
                    .ToList();
            }
            else if(age >= 2 && age <= 5)
            {
                return _context.Animals
                    .Where(a => a.Age >= 2 && a.Age <=5)
                    .ToList();
            }
            else
            {
                return _context.Animals
                    .Where(a => a.Age >= 6)
                    .ToList();
            }
        }

        public IEnumerable<Animal> GetAnimalsByState(AnimalState state)
        {
            return _context.Animals
                .Where(a => a.State == state)
                .ToList();
        }

        public IEnumerable<Animal> GetFilteredAnimals(AnimalState? state, int? ageFilter)
        {
            var query = _context.Animals.AsQueryable();


            if (state.HasValue)
            {
                query = query.Where(a => a.State == state.Value);
            }

            if (ageFilter.HasValue)
            {
                if (ageFilter.Value == 1) 
                {
                    query = query.Where(a => a.Age >= 0 && a.Age <= 1);
                }
                else if (ageFilter.Value == 2) 
                {
                    query = query.Where(a => a.Age >= 2 && a.Age <= 5);
                }
                else if (ageFilter.Value == 6)
                {
                    query = query.Where(a => a.Age >= 6);
                }
            }

            return query.ToList();
        }
    }
}