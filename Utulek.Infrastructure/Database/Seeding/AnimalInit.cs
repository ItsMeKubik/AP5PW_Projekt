using Utulek.Domain.Entities;

namespace Utulek.Infrastructure
{
    internal class AnimalInit
    {
        public IList<Animal> GetAnimals()
        {
            IList<Animal> animals = new List<Animal>();

            animals.Add(new Animal()
            {
                Id = 1,
                Name = "Vilíček",
                Gender = AnimalGender.Male,
                Age = 4,
                State = AnimalState.Adopted,
                Description = "Mladý kocourek se zrzavo-bílým zbarvením a přátelskou povahou. Vilíček je velmi kontaktní a důvěřivý kocourek, který miluje a aktivně vyhledává společnost lidí. Trpí paradontózou a příspěvky nám proto velmi pomohou k mírnění této nemoci.",
                AnimalCategoryId = 1,
                NumberOfAdoptees = 1
            });

            animals.Add(new Animal()
            {
                Id = 2,
                Name = "Minda",
                Gender = AnimalGender.Female,
                Age = 1,
                State = AnimalState.ForAdoption,
                Description = "Bílá kočička s výraznou povahou. Minda před mazlením preferuje škrábání za oušky, když spí ve svém královském pelíšku. Nemá ráda špatné počasí a když jí něco vadí, je odhodlaná se prát, dokud nebude po jejím.",
                AnimalCategoryId = 1,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 3,
                Name = "Karel",
                Gender = AnimalGender.Male,
                Age = 5,
                State = AnimalState.Departed,
                Description = "Umí mluvit",
                AnimalCategoryId = 3,
                NumberOfAdoptees = 2
            });

            animals.Add(new Animal()
            {
                Id = 4,
                Name = "Božena",
                Gender = AnimalGender.Female,
                Age = 4,
                State = AnimalState.ForAdoption,
                Description = "Spí 20 hodin denně",
                AnimalCategoryId = 4,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 5,
                Name = "Arnold",
                Gender = AnimalGender.Male,
                Age = 10,
                State = AnimalState.ForAdoption,
                Description = "Arnold je labradorský retrívr, který nenávidí lidský kontakt a i přes jeho věk má velmi výraznou a komplexní povahu. Rád plave a při jeho adopci budete dostávat týdenní videa jeho koupání.",
                AnimalCategoryId = 2,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 6,
                Name = "Josef",
                Gender = AnimalGender.Male,
                Age = 0,
                State = AnimalState.ForAdoption,
                Description = "Kuře",
                AnimalCategoryId = 3,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 7,
                Name = "Sněženka",
                Gender = AnimalGender.Female,
                Age = 5,
                State = AnimalState.ForAdoption,
                Description = "Čistokrevná mainská mývalí kočka s temperamentní a bojovnou povahou. Se psy se nesnáší a často s nimi vyvolává konflikty, proto ji držíme v prostorech bez psích společníků.",
                AnimalCategoryId = 1,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 8,
                Name = "Přemysl",
                Gender = AnimalGender.Male,
                Age = 17,
                State = AnimalState.ForAdoption,
                Description = "Zvědavý, ale trochu plachý papoušek, který potřebuje čas na získání důvěry. Nemá rád prudké pohyby ani hlasité zvuky.",
                AnimalCategoryId = 3,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 9,
                Name = "Blesk",
                Gender = AnimalGender.Male,
                Age = 7,
                State = AnimalState.ForAdoption,
                Description = "Energický a hravý pes, který miluje dlouhé procházky, společný běh s páníčkem a aportování. S ostatními psy vychází dobře, ale občas bývá příliš divoký.",
                AnimalCategoryId = 2,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 10,
                Name = "Cita",
                Gender = AnimalGender.Female,
                Age = 16,
                State = AnimalState.Departed,
                Description = "Opustila nás fenka, na kterou nikdy nezapomeneme. Věrně střežila náš útulek a vždy nás upozornila na každého, kdo se přiblížil. Přestože neměla příliš ráda fyzický kontakt, svými činy nám každý den dokazovala její lásku k lidem.",
                AnimalCategoryId = 2,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 11,
                Name = "Snuffles",
                Gender = AnimalGender.Female,
                Age = 2,
                State = AnimalState.ForAdoption,
                Description = "Snuffles je mladá fenka plemene svatohubertského psa s přátelskou a zvídavou povahou. Miluje dlouhé procházky, při kterých může objevovat nové pachy. Je velmi společenská, ale občas trochu tvrdohlavá, zvlášť když zachytí zajímavou stopu.",
                AnimalCategoryId = 2,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 12,
                Name = "Daisy",
                Gender = AnimalGender.Female,
                Age = 3,
                State = AnimalState.Departed,
                Description = "Daisy byla statečná křečka, která se ani po amputaci zadní nožky nevzdala své chuti do života. Navzdory svému handicapu si užívala každý den a dožila se krásných tří let.",
                AnimalCategoryId = 4,
                NumberOfAdoptees = 0
            });

            animals.Add(new Animal()
            {
                Id = 13,
                Name = "Bedřich",
                Gender = AnimalGender.Male,
                Age = 3,
                State = AnimalState.Departed,
                Description = "Béďa byl náš malý společník, který se dožil úctyhodných tří let. I přes svou drobnou velikost po sobě zanechal velkou stopu v našich srdcích.",
                AnimalCategoryId = 4,
                NumberOfAdoptees = 0
            });

            return animals;
        }
    }
}