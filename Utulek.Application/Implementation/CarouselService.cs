using System.Collections.Generic;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Application.Implementation
{
    public class CarouselService : ICarouselService
    {
        private readonly ICarouselRepository _carouselRepository;

        public CarouselService(ICarouselRepository carouselRepository)
        {
            _carouselRepository = carouselRepository;
        }

        public IEnumerable<Carousel> GetAllCarousels(string? includeProperties = null)
        {
            return _carouselRepository.GetAll(includeProperties);
        }

        public Carousel? GetCarouselById(int id)
        {
            return _carouselRepository.GetById(id);
        }

        public void AddCarousel(Carousel carousel)
        {
            _carouselRepository.Add(carousel);
        }

        public void UpdateCarousel(Carousel carousel)
        {
            _carouselRepository.Update(carousel);
        }

        public void DeleteCarousel(int id)
        {
            _carouselRepository.Delete(id);
        }
    }
}