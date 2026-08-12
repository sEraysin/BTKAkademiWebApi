using Entities.Exceptions;
using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public class CategoryManager : ICategoryService
    {
        private readonly IRepositoryManager _manager;

        public CategoryManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(bool trackChanges)
        {
            return await _manager.Category.GetAll(trackChanges);
        }

        public async Task<Category> GetOneCategoryByIdAsync(int id, bool trackChanges)
        {
            var category = await _manager.Category
                .GetOneCategoryByIdAsync(id, trackChanges);

            if (category is null)
                throw new CategoryNotFoundException(id);


            return category;
        }

        public async Task CreateOneCategoryAsync(Category category)
        {
            _manager.Category.CreateOneCategory(category);

            await _manager.SaveAsync();
        }

        public async Task UpdateOneCategoryAsync(
            int id,
            Category category,
            bool trackChanges)
        {
            var entity = await _manager.Category
                .GetOneCategoryByIdAsync(id, trackChanges);

            if (entity is null)
                throw new Exception($"Category with id: {id} could not be found.");

            entity.CategoryName = category.CategoryName;

            _manager.Category.UpdateOneCategory(entity);

            await _manager.SaveAsync();
        }

        public async Task DeleteOneCategoryAsync(int id, bool trackChanges)
        {
            var entity = await _manager.Category
                .GetOneCategoryByIdAsync(id, trackChanges);

            if (entity is null)
                throw new Exception($"Category with id: {id} could not be found.");

            _manager.Category.DeleteOneCategory(entity);

            await _manager.SaveAsync();
        }
    }
}