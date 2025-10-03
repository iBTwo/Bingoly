using Bingoly.Models;

namespace Bingoly.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<string> AddCategoryAsync(Category category);
        Task<bool> CategoryNameExistsAsync(string categoryName);
        Task<IEnumerable<Category>> GetAllCategoriesAsync(int skip, int take, string? searchtext);
        Task<int?> GetCategoryIdByNameAsync(string? categoryName);
        Task<string?> GetCategoryNameByIdAsync(int? categoryId);
        Task<IEnumerable<Category>> GetAllCategoriesWithVocabularyCountAsync();
        Task UpdateCategoryNameAsync(int categoryId, string categoryName);
        Task DeleteCategoryAsync(int categoryId);
    }
}
