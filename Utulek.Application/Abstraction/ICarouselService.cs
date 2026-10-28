using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Abstraction;

public interface ICarouselService
{
    IEnumerable<Carousel> GetAllCarousels(string? includeProperties = null);
    Carousel? GetCarouselById(int id);
    void AddCarousel(Carousel carousel);
    void UpdateCarousel(Carousel carousel);
    void DeleteCarousel(int id);
}