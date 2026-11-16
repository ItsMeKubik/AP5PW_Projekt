using System.ComponentModel.DataAnnotations;
namespace Utulek.Domain.Entities;
public enum AnimalState
{
    [Display(Name="K adopci")]
    ForAdoption,
    [Display(Name="Adoptované")]
    Adopted,
        [Display(Name="Zesnulé")]
    Deceased,
        [Display(Name="Již není v útulku")]
    Departed,
        [Display(Name="V archivu")]
    Archived
}