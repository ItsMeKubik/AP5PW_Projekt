namespace Utulek.Domain.Entities.Interfaces.Repository;

public interface IAdoptionRepository : IRepository<Adoption>
{
    Adoption? GetAdoptionWithDetails(int id);
    IEnumerable<Adoption> GetAdoptionsByUser(int userId);
    int GetAdoptedAnimalsCountThisMonth();
}