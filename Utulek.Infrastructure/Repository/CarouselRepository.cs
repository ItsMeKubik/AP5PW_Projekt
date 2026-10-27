using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;
using Utulek.Infrastructure.Database;

namespace Utulek.Infrastructure.Repository
{
    public class CarouselRepository : Repository<Carousel>, ICarouselRepository
    {
        public CarouselRepository(UtulekDbContext context) : base(context)
        {
        }
    }
}