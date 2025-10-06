using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bingoly.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CategoryService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<string> AddCategoryAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                return "Sao ko đặt tên đi =))";
            }

            if (category.CategoryName.Length > 20)
            {
                return "Chủ đề gì mà dài dữ vậy ba :)";
            }

            if (await CategoryNameExistsAsync(category.CategoryName))
            {
                return "Có rồi thêm chi nũa vậy ní ơi!";
            }

            try
            {
                using var context = _contextFactory.CreateDbContext();
                context.Categories.Add(category);
                await context.SaveChangesAsync();
                return string.Empty;
            }
            catch
            {
                return "Lỗi rồi nhắn lại với người bán app để sửa nha ^.^";
            }
        }

        public async Task<bool> CategoryNameExistsAsync(string categoryName)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories.AsNoTracking().AnyAsync(xuanly => EF.Functions.Collate(xuanly.CategoryName, "NOCASE") == categoryName);
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(int skip, int take, string? searchtext)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.Categories.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchtext))
            {
                query = query.Where(xuanly => EF.Functions.Like(xuanly.CategoryName, $"%{searchtext.Trim()}%"));
            }

            // Sắp xếp theo chữ cái đầu tiên (A-Z), sau đó theo tên
            return await query.OrderBy(c => c.CategoryName.ToUpper().Substring(0, 1)).ThenBy(c => c.CategoryName).Skip(skip).Take(take).ToListAsync();

        }

        public async Task<int?> GetCategoryIdByNameAsync(string? categoryName)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories.AsNoTracking().Where(xuanly => EF.Functions.Collate(xuanly.CategoryName, "NOCASE") == categoryName).Select(c => (int?)c.CategoryId).FirstOrDefaultAsync();
        }

        public async Task<string?> GetCategoryNameByIdAsync(int? categoryId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories.AsNoTracking().Where(xuanly => xuanly.CategoryId == categoryId).Select(c => c.CategoryName).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesWithVocabularyCountAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            var categories = await context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryName.ToUpper().Substring(0, 1))
                .ThenBy(c => c.CategoryName)
                .Select(c => new Category
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    TotalVocabulary = context.Vocabularies.AsNoTracking().Count(v => v.CategoryId == c.CategoryId)
                }).ToListAsync();
            return categories;
        }

        public async Task UpdateCategoryNameAsync(int categoryId, string categoryName)
        {
            using var context = _contextFactory.CreateDbContext();
            var category = await context.Categories.FirstOrDefaultAsync(c => c.CategoryId == categoryId);
            category!.CategoryName = categoryName;
            await context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int categoryId)
        {
            using var context = _contextFactory.CreateDbContext();
            var category = await context.Categories.FirstOrDefaultAsync(c => c.CategoryId == categoryId);
            context.Categories.Remove(category!);
            await context.SaveChangesAsync();
        }

    }
}
