using Utulek.Domain.Entities;

public static class AnimalDisplayHelper
{
    public static string GetAnimalName(
        AnimalType? type,
        AnimalGender gender)
    {
        bool male = gender == AnimalGender.Male;

        return type switch
        {
            AnimalType.Cat => male ? "Kocourek" : "Kočička",
            AnimalType.Dog => male ? "Pejsek" : "Fenka",
            AnimalType.Parrot => "Papoušek",
            AnimalType.Hamster => "Křeček",
            _ => "Zvířátko"
        };
    }

    public static string GetStatusText(
        AnimalState state,
        AnimalGender gender,
        AnimalType? type)
    {
        bool male = gender == AnimalGender.Male;
        string animalName = GetAnimalName(type, gender);

        return state switch
        {
            AnimalState.Adopted => male ? "Adoptovaný" : "Adoptovaná",
            AnimalState.ForAdoption => male ? "Připraven k adopci" : "Připravena k adopci",
            AnimalState.Deceased => $"{animalName} je na lepším místě",
            AnimalState.Departed => $"{animalName} již není k dispozici v našem útulku",
            _ => "Stav není znám"
        };
    }
    public static string GetIntroduction(Animal animal)
    {
        string possessive = animal.Gender switch
        {   AnimalGender.Male => "Jeho",
            AnimalGender.Female => "Její",
            _=> "Jeho"
        };

        string status = GetStatusText(
            animal.State,
            animal.Gender,
            animal.AnimalCategory?.AnimalType
        );

        return $"Tohle je {animal.Name}! {possessive} stav: {status}";
    }
}