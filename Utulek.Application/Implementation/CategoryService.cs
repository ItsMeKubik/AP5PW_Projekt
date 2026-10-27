using System.Collections.Generic;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Application.Implementation
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IEnumerable<AnimalCategory> GetAllCategories(string? includeProperties = null)
        {
            return _categoryRepository.GetAll(includeProperties);
        }

        public AnimalCategory? GetCategoryById(int id)
        {
            return _categoryRepository.GetById(id);
        }

        public void AddCategory(AnimalCategory category)
        {
            _categoryRepository.Add(category);
        }

        public void UpdateCategory(AnimalCategory category)
        {
            _categoryRepository.Update(category);
        }

        public void DeleteCategory(int id)
        {
            _categoryRepository.Delete(id);
        }
    }
}