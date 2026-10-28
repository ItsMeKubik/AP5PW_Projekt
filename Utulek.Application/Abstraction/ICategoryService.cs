using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Abstraction;

public interface ICategoryService
{
    IEnumerable<AnimalCategory> GetAllCategories(string? includeProperties = null);
    AnimalCategory? GetCategoryById(int id);
    void AddCategory(AnimalCategory category);
    void UpdateCategory(AnimalCategory category);
    void DeleteCategory(int id);
}