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

        public async Task<PracticeStatistics> GetPracticeStatisticsAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var today = DateTime.Today;

                var vocabStats = await context.Vocabularies
                    .AsNoTracking()
                    .GroupBy(_ => 1)
                    .Select(g => new
                    {
                        BelowProficient = g.Count(v => v.Proficient < 100 && v.CreatedDate.Date != today),
                        Favorite = g.Count(v => v.IsFavorite),
                        Proficient = g.Count(v => v.Proficient == 100),
                        NewToday = g.Count(v => v.CreatedDate.Date == today)
                    })
                    .FirstOrDefaultAsync();

                var categoryCount = await context.Categories.AsNoTracking().CountAsync();

                return new PracticeStatistics(
                    vocabStats?.BelowProficient ?? 0,
                    vocabStats?.Favorite ?? 0,
                    categoryCount,
                    vocabStats?.Proficient ?? 0,
                    vocabStats?.NewToday ?? 0
                );
            }
            catch
            {
                return new PracticeStatistics(0, 0, 0, 0, 0);
            }
        }
    }
}
