using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Abstraction
{
    public interface ICarouselService
    {
        IEnumerable<Carousel> GetAllCarousels();
        Carousel? GetCarouselById(int id);
        void AddCarousel(Carousel carousel);
        void UpdateCarousel(Carousel carousel);
        void DeleteCarousel(int id);
    }
}