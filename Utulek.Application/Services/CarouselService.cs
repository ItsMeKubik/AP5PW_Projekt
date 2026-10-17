using System.Collections.Generic;
using Utulek.Application.Interfaces;
using Utulek.Domain.Entities;
using Utulek.Infrastructure.Repositories;

namespace Utulek.Application.Services
{
    public class CarouselService : ICarouselService
    {
        private readonly IRepository<Carousel> _carouselRepository;

        public CarouselService(IRepository<Carousel> carouselRepository)
        {
            _carouselRepository = carouselRepository;
        }

        public IEnumerable<Carousel> GetAllCarousels()
        {
            return _carouselRepository.GetAll("Animal");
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