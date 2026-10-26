using System.ComponentModel.DataAnnotations;
public enum AnimalType
{
    [Display(Name="Kočky")]
    Cat,
    [Display(Name="Psi")]
    Dog,
    [Display(Name="Papoušci")]
    Parrot,
    [Display(Name="Křečci")]
    Hamster
}