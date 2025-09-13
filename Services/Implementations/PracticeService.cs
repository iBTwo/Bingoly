using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bingoly.Services.Implementations
{
    public partial class PracticeService : IPracticeService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public PracticeService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<int> CountVocabulariesBelowProficientAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                return await context.Vocabularies.AsNoTracking().CountAsync(Xuanly => Xuanly.Proficient < 100 && Xuanly.CreatedDate.Date != DateTime.Today);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> CountVocabulariesFavoriteAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                return await context.Vocabularies.AsNoTracking().CountAsync(Xuanly => Xuanly.IsFavorite);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> CountCategoryAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                return await context.Categories.AsNoTracking().CountAsync();
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> CountVocabularyProficientAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                return await context.Vocabularies.AsNoTracking().CountAsync(Xuanly => Xuanly.Proficient == 100);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> CountVocabularyNewAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                return await context.Vocabularies.AsNoTracking().CountAsync(Xuanly => Xuanly.CreatedDate.Date == DateTime.Today);
            }
            catch
            {
                return 0;
            }
        }
    }
}
