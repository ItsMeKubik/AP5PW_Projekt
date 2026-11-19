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
                Title = "Vilíček",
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

            carousels.Add(new Carousel
            {
                Id = 5,
                ImageSrc = "/images/animals/c63646a21a1d41eea26ec8f879991e10.jpg",
                Title = "Arnold",
                ImageAlt = "Labrador Arnold",
                AnimalId = 5
            });

            carousels.Add(new Carousel
            {
                Id = 6,
                ImageSrc = "/images/animals/4f1d3fbf7a1b498885dcfdd76d9bbaba.jpg",
                Title = "Josef",
                ImageAlt = "Kuře Josef",
                AnimalId = 6
            });

            carousels.Add(new Carousel
            {
                Id = 7,
                ImageSrc = "/images/animals/f7fca0eccecd4b13a85a2011c3de0aa9.png",
                Title = "Sněženka",
                ImageAlt = "Mainská mývalí kočka Sněženka",
                AnimalId = 7
            });


            carousels.Add(new Carousel
            {
                Id = 8,
                ImageSrc = "/images/animals/Utulek.Web/wwwroot/images/animals/1f3d0bad8abc4aa08354a71614492d33.jpeg",
                Title = "Přemysl",
                ImageAlt = "Tukan Přemysl",
                AnimalId = 8
            });


            carousels.Add(new Carousel
            {
                Id = 9,
                ImageSrc = "/images/animals/Utulek.Web/wwwroot/images/animals/12b782ff3b034f5f8ee22ffe87dcd845.jpg",
                Title = "Blesk",
                ImageAlt = "Pes Blesk",
                AnimalId = 9
            });


            carousels.Add(new Carousel
            {
                Id = 10,
                ImageSrc = "/images/animals/d2f358ee081340caabd528f470ba32dd.jpg",
                Title = "Cita",
                ImageAlt = "Fenka německého ovčáka Cita",
                AnimalId = 10
            });


            carousels.Add(new Carousel
            {
                Id = 11,
                ImageSrc = "/images/animals/5882a63b48b7443eba0fe4d20e7a7deb.jpeg",
                Title = "Snuffles",
                ImageAlt = "Svatohubertská fenka Snuffles",
                AnimalId = 11
            });


            carousels.Add(new Carousel
            {
                Id = 12,
                ImageSrc = "/images/animals/438a9a5c649b4fc8926122143b2ff818.jpeg",
                Title = "Daisy",
                ImageAlt = "Křečka Daisy",
                AnimalId = 12
            });

            carousels.Add(new Carousel
            {
                Id = 13,
                ImageSrc = "/images/animals/d6bcb979082447619cf622d5d9617cf5.jpeg",
                Title = "Bedřich",
                ImageAlt = "Křeček Bedřich",
                AnimalId = 13
            });   

            return carousels;
        }
    } 
}


