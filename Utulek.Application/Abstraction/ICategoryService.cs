using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Abstraction
{
    public interface ICategoryService
    {
        IEnumerable<AnimalCategory> GetAllCategories();
    }
}