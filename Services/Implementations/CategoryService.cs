using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bingoly.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _Context;

        public CategoryService(ApplicationDbContext context)
        {
            _Context = context;
        }

        public async Task AddCategoryAsync(Category category)
        {
            _Context.Categories.Add(category);
            await _Context.SaveChangesAsync();
        }

        public async Task<bool> CategoryNameExistsAsync(string categoryName)
        {
            return await _Context.Categories.AnyAsync(xuanly => EF.Functions.Collate(xuanly.CategoryName, "NOCASE") == categoryName);
        }

        public async Task<string> ValidateCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return "Sao ko đặt tên đi =))";
            }
            if (categoryName.Length > 50)
            {
                return "Chủ đề gì mà dài dữ vậy ba :)";
            }
            if (await CategoryNameExistsAsync(categoryName))
            {
                return "Có rồi thêm chi nũa vậy ní ơi!";
            }
            return string.Empty;
        }
    }
}
