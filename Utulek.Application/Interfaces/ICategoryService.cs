using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Interfaces
{
    public interface ICategoryService
    {
        IEnumerable<AnimalCategory> GetAllCategories();
    }
}