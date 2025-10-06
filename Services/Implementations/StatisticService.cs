using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bingoly.Services.Implementations
{
    public class StatisticService : IStatisticService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public StatisticService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<(int Total, int Proficient)> GetVocabularyStatisticsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var total = await context.Vocabularies.AsNoTracking().CountAsync();
            var proficient = await context.Vocabularies.AsNoTracking().CountAsync(v => v.Proficient == 100);

            return (total, proficient);
        }
    }
}
