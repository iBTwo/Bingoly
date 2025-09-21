using Bingoly.Assets;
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

        public async Task<IEnumerable<WordDTO>> Case1(int quantity)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var today = DateTime.Today;
                var result = new List<WordDTO>();

                for (int daysBack = 1; daysBack <= 7; daysBack++)
                {
                    var targetDate = today.AddDays(-daysBack);

                    var wordsForDay = await context.Vocabularies.AsNoTracking()
                        .Where(v => v.CreatedDate.Date == targetDate && v.CorrectTracking < 5)
                        .OrderBy(v => v.LastStudiedDate)
                        .Take(quantity - result.Count)
                        .Select(v => new WordDTO
                        {
                            VocabularyId = v.VocabularyId,
                            EnglishWord = v.EnglishWord,
                            VietnameseWord = v.VietnameseWord,
                            Note = v.Note,
                            CreatedDate = v.CreatedDate,
                            CorrectCount = v.CorrectCount,
                            WrongCount = v.WrongCount,
                            Proficient = v.Proficient,
                            CorrectTracking = v.CorrectTracking,
                            LastStudiedDate = v.LastStudiedDate
                        }).ToListAsync();

                    result.AddRange(wordsForDay);

                    // Nếu đã đủ số lượng thì dừng
                    if (result.Count == quantity)
                    {
                        break;
                    }
                }

                return result;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> Case2(int quantity)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var today = DateTime.Today;
                var result = new List<WordDTO>();

                for (int daysBack = 1; daysBack <= 3; daysBack++)
                {
                    var targetDate = today.AddDays(-daysBack);

                    var wordsForDay = await context.Vocabularies.AsNoTracking()
                        .Where(v => v.LastStudiedDate.Date == targetDate && v.CorrectTracking < 5 && !(v.Proficient >= 80 && v.Proficient <= 99 && v.CorrectTracking >= 2))
                        .OrderBy(v => v.CreatedDate)
                        .Take(quantity - result.Count)
                        .Select(v => new WordDTO
                        {
                            VocabularyId = v.VocabularyId,
                            EnglishWord = v.EnglishWord,
                            VietnameseWord = v.VietnameseWord,
                            Note = v.Note,
                            CreatedDate = v.CreatedDate,
                            CorrectCount = v.CorrectCount,
                            WrongCount = v.WrongCount,
                            Proficient = v.Proficient,
                            CorrectTracking = v.CorrectTracking,
                            LastStudiedDate = v.LastStudiedDate
                        }).ToListAsync();

                    result.AddRange(wordsForDay);

                    // Nếu đã đủ số lượng thì dừng
                    if (result.Count == quantity)
                    {
                        break;
                    }
                }

                return result;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> Case3(int quantity)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var words = await context.Vocabularies.AsNoTracking()
                    .Where(v => v.Proficient <= 50 && v.CorrectTracking < 3)
                    .OrderByDescending(v => v.CorrectCount + v.WrongCount) // TotalStudyCount nhiều nhất
                    .ThenByDescending(v => v.WrongCount) // Sai nhiều nhất
                    .Take(quantity)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Note = v.Note,
                        CreatedDate = v.CreatedDate,
                        CorrectCount = v.CorrectCount,
                        WrongCount = v.WrongCount,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking,
                        LastStudiedDate = v.LastStudiedDate
                    }).ToListAsync();

                return words;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> Case4(int quantity)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var words = await context.Vocabularies.AsNoTracking()
                    .Where(v => v.Proficient >= 80 && v.Proficient <= 99)
                    .OrderBy(x => Guid.NewGuid())
                    .Take(quantity)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Note = v.Note,
                        CreatedDate = v.CreatedDate,
                        CorrectCount = v.CorrectCount,
                        WrongCount = v.WrongCount,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking,
                        LastStudiedDate = v.LastStudiedDate
                    }).ToListAsync();

                return words;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> Case6(int quantity)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var words = await context.Vocabularies.AsNoTracking().Where(v => v.Proficient < 80 && v.CreatedDate.Date != DateTime.Today).OrderBy(v => v.LastStudiedDate).Take(quantity)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Note = v.Note,
                        CreatedDate = v.CreatedDate,
                        CorrectCount = v.CorrectCount,
                        WrongCount = v.WrongCount,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking,
                        LastStudiedDate = v.LastStudiedDate
                    }).ToListAsync();

                // Fallback: nếu không có từ nào có Proficient < 80% thì gọi Case4
                if (!words.Any())
                {
                    return await Case4(quantity);
                }

                return words;
            }
            catch
            {
                return [];
            }
        }
    }
}
