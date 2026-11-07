using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Utulek.Domain.Entities;

namespace Utulek.Web.Models;

public class AnimalFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Zadejte jméno zvířete.")]
    [StringLength(50, ErrorMessage = "Jméno může mít nejvýše 50 znaků.")]
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }

    [EnumDataType(typeof(AnimalState))]
    public AnimalState State { get; set; }

    [EnumDataType(typeof(AnimalGender))]
    public AnimalGender Gender { get; set; }
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Zadejte platné ID kategorie.")]
    public int AnimalCategoryId { get; set; }

    [Range(0, int.MaxValue)]
    public int NumberOfAdoptees { get; set; }

    public Carousel? Image { get; set; }
    public IFormFile? ImageFile { get; set; }
}