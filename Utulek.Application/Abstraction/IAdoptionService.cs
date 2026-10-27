using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Abstraction;

public interface IAdoptionService
{
    IEnumerable<Adoption> GetAllAdoptions(string? includeProperties = null);
    Adoption? GetAdoptionById(int id);
    void AddAdoption(Adoption adoption);
    void UpdateAdoption(Adoption adoption);
    void DeleteAdoption(int id);
    Adoption? GetAdoptionWithDetails(int id);
    IEnumerable<Adoption> GetAdoptionsByUser(int userId);
    int GetAdoptedAnimalsCountThisMonth();
}