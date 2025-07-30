using Bingoly.Models;

namespace Bingoly.Services.Interfaces
{
    public interface ICategoryService
    {
        Task AddCategoryAsync(Category category);
        Task<bool> CategoryNameExistsAsync(string categoryName);
        Task<string> ValidateCategory(string categoryName);
    }
}
