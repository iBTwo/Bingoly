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

        public async Task<(int CurrentStreak, int LongestStreak, int TotalStudyHours, TimeSpan TodayDuration)> GetStreakStatisticsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var userProfile = await context.UserProfiles.AsNoTracking().FirstOrDefaultAsync();
            if (userProfile == null)
            {
                return (0, 0, 0, TimeSpan.Zero);
            }

            var records = await context.DailyStudyRecords
                .AsNoTracking()
                .Select(r => new { r.StudyDate, r.TotalStudyDuration })
                .ToListAsync();

            var totalHours = (int)records.Sum(r => r.TotalStudyDuration.TotalHours);
            var todayDuration = records.FirstOrDefault(r => r.StudyDate.Date == DateTime.Today)?.TotalStudyDuration ?? TimeSpan.Zero;

            return (userProfile.CurrentStreak, userProfile.LongestStreak, totalHours, todayDuration);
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
                todayRecord = new DailyStudyRecord
                {
                    StudyDate = today,
                    TotalStudyDuration = duration,
                    CorrectCount = correctCount,
                    WrongCount = wrongCount
                };
                context.DailyStudyRecords.Add(todayRecord);

                var userProfile = await context.UserProfiles.FirstOrDefaultAsync();
                if (userProfile == null)
                {
                    userProfile = new UserProfile();
                    context.UserProfiles.Add(userProfile);
                }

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

    }
}
