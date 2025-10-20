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
                        NewToday = g.Count(v => v.CreatedDate.Date == today),
                        Wrong = g.Count(v => (v.CorrectCount + v.WrongCount) >= 10
                            && v.WrongCount * 10 >= (v.CorrectCount + v.WrongCount) * 3
                            && v.Proficient < 80
                            && v.CorrectTracking < 4)
                    })
                    .FirstOrDefaultAsync();

                var categoryCount = await context.Categories.AsNoTracking().CountAsync();

                var sessionsToday = await context.DailyStudyRecords
                    .AsNoTracking()
                    .Where(r => r.StudyDate.Date == today)
                    .Select(r => r.PracticeSessionsCount)
                    .FirstOrDefaultAsync();

                return new PracticeStatistics(
                    vocabStats?.BelowProficient ?? 0,
                    vocabStats?.Favorite ?? 0,
                    categoryCount,
                    vocabStats?.Proficient ?? 0,
                    vocabStats?.NewToday ?? 0,
                    vocabStats?.Wrong ?? 0,
                    sessionsToday
                );
            }
            catch
            {
                return new PracticeStatistics(0, 0, 0, 0, 0, 0, 0);
            }
        }

        public async Task<(int BelowProficient, int Proficient, int Wrong, int SessionsToday)> GetPracticeCountUpdateAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var today = DateTime.Today;

                var counts = await context.Vocabularies
                    .AsNoTracking()
                    .GroupBy(_ => 1)
                    .Select(g => new
                    {
                        BelowProficient = g.Count(v => v.Proficient < 100 && v.CreatedDate.Date != today),
                        Proficient = g.Count(v => v.Proficient == 100),
                        Wrong = g.Count(v => (v.CorrectCount + v.WrongCount) >= 10
                            && v.WrongCount * 10 >= (v.CorrectCount + v.WrongCount) * 3
                            && v.Proficient < 80
                            && v.CorrectTracking < 4)
                    })
                    .FirstOrDefaultAsync();

                var sessionsToday = await context.DailyStudyRecords
                    .AsNoTracking()
                    .Where(r => r.StudyDate.Date == today)
                    .Select(r => r.PracticeSessionsCount)
                    .FirstOrDefaultAsync();

                return (
                    counts?.BelowProficient ?? 0,
                    counts?.Proficient ?? 0,
                    counts?.Wrong ?? 0,
                    sessionsToday
                );
            }
            catch
            {
                return (0, 0, 0, 0);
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
                            Pronunciation = v.Pronunciation!,
                            Note = v.Note,
                            Proficient = v.Proficient,
                            CorrectTracking = v.CorrectTracking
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
                        .Where(v => v.LastStudiedDate.Date == targetDate && v.CorrectTracking < 5 && !(v.Proficient >= 80 && v.Proficient < 100 && v.CorrectTracking >= 2))
                        .OrderBy(v => v.CreatedDate)
                        .Take(quantity - result.Count)
                        .Select(v => new WordDTO
                        {
                            VocabularyId = v.VocabularyId,
                            EnglishWord = v.EnglishWord,
                            VietnameseWord = v.VietnameseWord,
                            Pronunciation = v.Pronunciation!,
                            Note = v.Note,
                            Proficient = v.Proficient,
                            CorrectTracking = v.CorrectTracking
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
                    .Where(v => v.Proficient <= 50 && v.CorrectTracking < 3 && v.CreatedDate.Date != DateTime.Today)
                    .OrderByDescending(v => v.CorrectCount + v.WrongCount) // TotalStudyCount nhiều nhất
                    .ThenByDescending(v => v.WrongCount) // Sai nhiều nhất
                    .Take(quantity)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Pronunciation = v.Pronunciation!,
                        Note = v.Note,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking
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
                    .Where(v => v.Proficient >= 80 && v.Proficient < 100)
                    .OrderBy(v => EF.Functions.Random())
                    .Take(quantity)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Pronunciation = v.Pronunciation!,
                        Note = v.Note,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking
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
                        Pronunciation = v.Pronunciation!,
                        Note = v.Note,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking
                    }).ToListAsync();

                // Fallback: nếu không đủ từ thì bổ sung từ Case4
                if (words.Count < quantity)
                {
                    var remainingQuantity = quantity - words.Count;
                    var case4Words = await Case4(remainingQuantity);
                    words.AddRange(case4Words);
                }

                return words;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> GetProficientWordsAsync(int quantity)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var words = await context.Vocabularies.AsNoTracking()
                    .Where(v => v.Proficient == 100)
                    .OrderBy(v => v.LastProficientStudiedDate)
                    .Take(quantity)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Pronunciation = v.Pronunciation!,
                        Note = v.Note,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking
                    }).ToListAsync();

                return words;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> GetFavoriteWordsAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var words = await context.Vocabularies.AsNoTracking()
                    .Where(v => v.IsFavorite)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Pronunciation = v.Pronunciation!,
                        Note = v.Note,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking
                    }).ToListAsync();

                return words;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> GetNewWordsAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var today = DateTime.Today;

                var words = await context.Vocabularies.AsNoTracking()
                    .Where(v => v.CreatedDate.Date == today)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Pronunciation = v.Pronunciation!,
                        Note = v.Note,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking
                    }).ToListAsync();

                return words;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> GetCategoryWordsAsync(int categoryId)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var words = await context.Vocabularies.AsNoTracking()
                    .Where(v => v.CategoryId == categoryId)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Pronunciation = v.Pronunciation!,
                        Note = v.Note,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking
                    }).ToListAsync();

                return words;
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<WordDTO>> GetWrongWordsAsync(int quantity)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var words = await context.Vocabularies.AsNoTracking()
                    .Where(v => (v.CorrectCount + v.WrongCount) >= 10
                        && v.WrongCount * 10 >= (v.CorrectCount + v.WrongCount) * 3
                        && v.Proficient < 80
                        && v.CorrectTracking < 4)
                    .OrderByDescending(v => v.WrongCount * 1.0 / (v.CorrectCount + v.WrongCount))
                    .ThenByDescending(v => v.WrongCount)
                    .ThenBy(v => v.Proficient)
                    .Take(quantity)
                    .Select(v => new WordDTO
                    {
                        VocabularyId = v.VocabularyId,
                        EnglishWord = v.EnglishWord,
                        VietnameseWord = v.VietnameseWord,
                        Pronunciation = v.Pronunciation!,
                        Note = v.Note,
                        Proficient = v.Proficient,
                        CorrectTracking = v.CorrectTracking
                    }).ToListAsync();

                return words;
            }
            catch
            {
                return [];
            }
        }

        public async Task UpdateVocabularyStatsAsync(int vocabularyId, bool isCorrect, string mode, double scoreChange)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var vocabulary = await context.Vocabularies.FindAsync(vocabularyId);

                if (isCorrect)
                {
                    vocabulary!.CorrectCount++;
                    vocabulary.CorrectTracking++;
                }
                else
                {
                    vocabulary!.WrongCount++;
                    vocabulary.CorrectTracking = 0;
                }

                vocabulary.LastPracticedDate = DateTime.Now;

                if (mode == "Toàn bộ")
                {
                    vocabulary.LastStudiedDate = DateTime.Now;
                }

                if (mode == "Thành thạo")
                {
                    vocabulary.LastProficientStudiedDate = DateTime.Now;
                }

                vocabulary.Proficient = Math.Max(0, Math.Min(100, vocabulary.Proficient + scoreChange));

                await context.SaveChangesAsync();
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Error");
            }
        }

        public async Task<IEnumerable<string>> GetRandomVietnameseWordsAsync(int quantity, string excludeWord)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var words = await context.Vocabularies.AsNoTracking()
                    .Select(v => v.VietnameseWord)
                    .Distinct()
                    .Where(w => w != excludeWord)
                    .OrderBy(v => EF.Functions.Random())
                    .Take(quantity)
                    .ToListAsync();

                return words;
            }
            catch
            {
                return [];
            }
        }
    }
}
