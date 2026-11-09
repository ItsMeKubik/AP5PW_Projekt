namespace Utulek.Web.Models;
using Utulek.Domain.Entities;
public class AdminViewModel
{
    public string Search { get; set; } = string.Empty;
    public List<AdminRowViewModel> Users { get; set; } = new();
    public List<string> AvailableRoles { get; set; } = new();
}

public class AdminRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsLocked { get; set; }
    public bool IsCurrentUser { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class AnimalAdministrationViewModel
{
    public string Search { get; set; } = "";
    public List<Animal> Animals { get; set; } = new();
    public Dictionary<int, string?> ImageUrls { get; set; } = new();
}

public class AdoptionAdministrationViewModel
{
    public string Search { get; set; } = "";
    public List<Adoption> Adoptions { get; set; } = new();
}