using System.Collections.Generic;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Application.Implementation
{
    public class AdoptionService : IAdoptionService
    {
        private readonly IAdoptionRepository _adoptionRepository;

        public AdoptionService(IAdoptionRepository adoptionRepository)
        {
            _adoptionRepository = adoptionRepository;
        }

        public IEnumerable<Adoption> GetAllAdoptions(string? includeProperties = null)
        {
            return _adoptionRepository.GetAll(includeProperties);
        }

        public Adoption? GetAdoptionById(int id)
        {
            return _adoptionRepository.GetById(id);
        }

        public void AddAdoption(Adoption adoption)
        {
            _adoptionRepository.Add(adoption);
        }

        public void UpdateAdoption(Adoption adoption)
        {
            _adoptionRepository.Update(adoption);
        }

        public void DeleteAdoption(int id)
        {
            _adoptionRepository.Delete(id);
        }

        public Adoption? GetAdoptionWithDetails(int id)
        {
            return _adoptionRepository.GetAdoptionWithDetails(id);
        }

        public IEnumerable<Adoption> GetAdoptionsByUser(int userId)
        {
            return _adoptionRepository.GetAdoptionsByUser(userId);
        }

        public int GetAdoptedAnimalsCountThisMonth()
        {
            return _adoptionRepository.GetAdoptedAnimalsCountThisMonth();
        }
    }
}