using Utulek.Domain.Entities;

namespace Utulek.Infrastructure
{
    internal class CarouselInit
    {
        public IList<Carousel> GetCarouselsAnimals()
        {
            IList<Carousel> carousels = new List<Carousel>();

            carousels.Add(new Carousel
            {
                Id = 1,
                ImageSrc = "/images/animals/minda.jpg",
                Title = "M̵͈̽i̵͑͜n̶̢͝d̶̠̈ạ̵͝",
                ImageAlt = "M̵͈̽i̵͑͜n̶̢͝d̶̠̈ạ̵͝",
                AnimalId = 2
            });
            carousels.Add(new Carousel
            {
                Id = 2,
                ImageSrc = "/images/animals/vilicek.jpg",
                Title = "Vilíček UwU",
                ImageAlt = "Vilíček pod stromečkem",
                AnimalId = 1
            });

            carousels.Add(new Carousel
            {
                Id = 3,
                ImageSrc = "/images/animals/karel.jpg",
                Title = "Karel",
                ImageAlt = "Papoušek Karel",
                AnimalId = 3
            });

            carousels.Add(new Carousel
            {
                Id = 4,
                ImageSrc = "/images/animals/bozena.jpeg",
                Title = "Božena",
                ImageAlt = "Křečka Božena",
                AnimalId = 4
            });
            

            return carousels;
        }
    } 
}


