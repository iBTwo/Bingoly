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

            var stats = await context.Vocabularies
                .AsNoTracking()
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Total = g.Count(),
                    Proficient = g.Count(v => v.Proficient == 100)
                })
                .FirstOrDefaultAsync();

            return (stats?.Total ?? 0, stats?.Proficient ?? 0);
        }

        public async Task<(int CurrentStreak, int LongestStreak, int TotalStudyHours)> GetStreakStatisticsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var userProfile = await context.UserProfiles
                .AsNoTracking()
                .Select(u => new { u.CurrentStreak, u.LongestStreak })
                .FirstOrDefaultAsync();

            if (userProfile == null)
            {
                return (0, 0, 0);
            }

            var durations = await context.DailyStudyRecords
                .AsNoTracking()
                .Select(r => r.TotalStudyDuration)
                .ToListAsync();

            var totalHours = (int)durations.Sum(d => d.TotalHours);

            return (userProfile.CurrentStreak, userProfile.LongestStreak, totalHours);
        }

        public async Task<bool> HasStudiedTodayAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            return await context.DailyStudyRecords.AsNoTracking().AnyAsync(r => r.StudyDate.Date == DateTime.Today);
        }

        public async Task CheckAndResetStreakAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var today = DateTime.Today;
            var yesterday = today.AddDays(-1);

            var hadTodayRecord = await context.DailyStudyRecords
                .AsNoTracking()
                .AnyAsync(r => r.StudyDate.Date == today);

            if (hadTodayRecord)
            {
                return;
            }

            var hadYesterdayRecord = await context.DailyStudyRecords
                .AsNoTracking()
                .AnyAsync(r => r.StudyDate.Date == yesterday);

            if (!hadYesterdayRecord)
            {
                var userProfile = await context.UserProfiles.FirstOrDefaultAsync();
                if (userProfile == null)
                {
                    userProfile = new UserProfile();
                    context.UserProfiles.Add(userProfile);
                }
                else
                {
                    userProfile.CurrentStreak = 0;
                }
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateDailyStudyRecordAsync(int correctCount, int wrongCount, TimeSpan duration)
        {
            using var context = _contextFactory.CreateDbContext();

            var today = DateTime.Today;

            var todayRecord = await context.DailyStudyRecords.FirstOrDefaultAsync(r => r.StudyDate.Date == today);

            if (todayRecord == null)
            {
                var userProfile = await context.UserProfiles.FirstOrDefaultAsync();
                if (userProfile == null)
                {
                    userProfile = new UserProfile();
                    context.UserProfiles.Add(userProfile);
                }

                todayRecord = new DailyStudyRecord
                {
                    StudyDate = today,
                    TotalStudyDuration = duration,
                    CorrectCount = correctCount,
                    WrongCount = wrongCount,
                    GoalStudyMinutes = userProfile.DailyStudyTime,
                    GoalProficientWords = userProfile.ProficientWords,
                    GoalNonProficientWords = userProfile.NonProficientWords
                };
                context.DailyStudyRecords.Add(todayRecord);

                var yesterday = today.AddDays(-1);
                var hadYesterdayRecord = await context.DailyStudyRecords
                    .AsNoTracking()
                    .AnyAsync(r => r.StudyDate.Date == yesterday);

                if (hadYesterdayRecord)
                {
                    userProfile.CurrentStreak++;
                }
                else
                {
                    userProfile.CurrentStreak = 1;
                }

                if (userProfile.CurrentStreak > userProfile.LongestStreak)
                {
                    userProfile.LongestStreak = userProfile.CurrentStreak;
                }
            }
            else
            {
                todayRecord.TotalStudyDuration += duration;
                todayRecord.CorrectCount += correctCount;
                todayRecord.WrongCount += wrongCount;
            }

            todayRecord.PracticeSessionsCount++;

            var counts = await context.Vocabularies
                .AsNoTracking()
                .Where(v => v.LastPracticedDate.Date == today)
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Proficient = g.Count(v => v.Proficient == 100),
                    NonProficient = g.Count(v => v.Proficient < 100)
                })
                .FirstOrDefaultAsync();

            todayRecord.ProficientWordsCount = counts?.Proficient ?? 0;
            todayRecord.NonProficientWordsCount = counts?.NonProficient ?? 0;

            await context.SaveChangesAsync();
        }

        public async Task<(int GoalMinutes, double ActualMinutes, int GoalProficient, int ActualProficient, int GoalNonProficient, int ActualNonProficient, int CorrectCount, int WrongCount)> GetDailyGoalProgressAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var todayRecord = await context.DailyStudyRecords
                .AsNoTracking()
                .Where(r => r.StudyDate.Date == DateTime.Today)
                .Select(r => new
                {
                    r.GoalStudyMinutes,
                    r.TotalStudyDuration,
                    r.GoalProficientWords,
                    r.ProficientWordsCount,
                    r.GoalNonProficientWords,
                    r.NonProficientWordsCount,
                    r.CorrectCount,
                    r.WrongCount
                })
                .FirstOrDefaultAsync();

            if (todayRecord == null)
            {
                var userProfile = await context.UserProfiles
                    .AsNoTracking()
                    .Select(u => new { u.DailyStudyTime, u.ProficientWords, u.NonProficientWords })
                    .FirstAsync();
                return (
                    userProfile.DailyStudyTime,
                    0,
                    userProfile.ProficientWords,
                    0,
                    userProfile.NonProficientWords,
                    0,
                    0,
                    0
                );
            }

            return (
                todayRecord.GoalStudyMinutes,
                todayRecord.TotalStudyDuration.TotalMinutes,
                todayRecord.GoalProficientWords,
                todayRecord.ProficientWordsCount,
                todayRecord.GoalNonProficientWords,
                todayRecord.NonProficientWordsCount,
                todayRecord.CorrectCount,
                todayRecord.WrongCount
            );
        }

        public async Task<(int A1, int A2, int B1, int B2, int C1, int C2, int Unknown)> GetCefrStatisticsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var cefrCounts = await context.Vocabularies
                .AsNoTracking()
                .GroupBy(v => v.CefrLevel ?? "-")
                .Select(g => new { Level = g.Key, Count = g.Count() })
                .ToListAsync();

            var countDict = cefrCounts.ToDictionary(x => x.Level, x => x.Count);

            var a1 = countDict.GetValueOrDefault("A1", 0);
            var a2 = countDict.GetValueOrDefault("A2", 0);
            var b1 = countDict.GetValueOrDefault("B1", 0);
            var b2 = countDict.GetValueOrDefault("B2", 0);
            var c1 = countDict.GetValueOrDefault("C1", 0);
            var c2 = countDict.GetValueOrDefault("C2", 0);
            var unknown = countDict.GetValueOrDefault("-", 0);

            return (a1, a2, b1, b2, c1, c2, unknown);
        }

        public async Task<(int Noun, int Verb, int Adjective, int Adverb, int Unknown)> GetWordTypeStatisticsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var stats = await context.Vocabularies
                .AsNoTracking()
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Noun = g.Count(v => EF.Functions.Like(v.WordType, "%Noun%")),
                    Verb = g.Count(v => v.WordType == "Verb" ||
                                       v.WordType!.StartsWith("Verb,") ||
                                       EF.Functions.Like(v.WordType, "%, Verb,%") ||
                                       EF.Functions.Like(v.WordType, "%, Verb")),
                    Adjective = g.Count(v => EF.Functions.Like(v.WordType, "%Adjective%")),
                    Adverb = g.Count(v => EF.Functions.Like(v.WordType, "%Adverb%")),
                    Unknown = g.Count(v => v.WordType == "-")
                })
                .FirstOrDefaultAsync();

            return (stats?.Noun ?? 0, stats?.Verb ?? 0, stats?.Adjective ?? 0, stats?.Adverb ?? 0, stats?.Unknown ?? 0);
        }

        public async Task<IEnumerable<(DateTime Date, int Count)>> GetLast7DaysVocabularyAdditionsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var data = await context.Vocabularies
                .AsNoTracking()
                .Where(v => v.CreatedDate.Date < DateTime.Today)
                .GroupBy(v => v.CreatedDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Date)
                .Take(7)
                .OrderBy(x => x.Date)
                .ToListAsync();

            return data.Select(x => (x.Date, x.Count));
        }

        public async Task<double[]> GetAllAccuracyRatesAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var endDate = DateTime.Today.AddDays(-1);

            var firstRecord = await context.DailyStudyRecords
                .AsNoTracking()
                .OrderBy(r => r.StudyDate)
                .Select(r => r.StudyDate)
                .FirstOrDefaultAsync();

            var startDate = firstRecord != default ? firstRecord.Date : endDate;

            var records = await context.DailyStudyRecords
                .AsNoTracking()
                .Where(r => r.StudyDate.Date >= startDate && r.StudyDate.Date <= endDate)
                .Select(r => new { r.StudyDate, r.CorrectCount, r.WrongCount })
                .ToListAsync();

            var recordDict = records.ToDictionary(r => r.StudyDate.Date);

            var dayCount = (int)(endDate - startDate).TotalDays + 1;
            var result = new double[dayCount];
            var index = 0;

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (recordDict.TryGetValue(date, out var record))
                {
                    var total = record.CorrectCount + record.WrongCount;
                    result[index] = total == 0 ? 0 : (double)record.CorrectCount / total * 100;
                }
                else
                {
                    result[index] = 0;
                }
                index++;
            }

            return result;
        }

        public async Task<Dictionary<int, DailyStudyRecord>> GetMonthlyStudyRecordsAsync(int year, int month)
        {
            using var context = _contextFactory.CreateDbContext();

            return await context.DailyStudyRecords
                .AsNoTracking()
                .Where(r => r.StudyDate.Year == year && r.StudyDate.Month == month)
                .ToDictionaryAsync(r => r.StudyDate.Day);
        }
    }
}
