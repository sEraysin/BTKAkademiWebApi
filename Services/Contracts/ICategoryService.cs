using Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync(bool trackChanges);

        Task<Category> GetOneCategoryByIdAsync(
            int id,
            bool trackChanges);

        Task CreateOneCategoryAsync(Category category);

        Task UpdateOneCategoryAsync(
            int id,
            Category category,
            bool trackChanges);

        Task DeleteOneCategoryAsync(
            int id,
            bool trackChanges);
    }
}