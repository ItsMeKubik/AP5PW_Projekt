using System.Collections.Generic;
using Utulek.Application.Interfaces;
using Utulek.Domain.Entities;
using Utulek.Infrastructure.Repositories;

namespace Utulek.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<AnimalCategory> _categoryRepository;

        public CategoryService(IRepository<AnimalCategory> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IEnumerable<AnimalCategory> GetAllCategories()
        {
            return _categoryRepository.GetAll();
        }
    }
}