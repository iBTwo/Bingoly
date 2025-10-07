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

        public async Task CheckAndResetStreakAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var today = DateTime.Today;
            var yesterday = today.AddDays(-1);

            var userProfile = await context.UserProfiles.FirstOrDefaultAsync();
            if (userProfile == null)
            {
                userProfile = new UserProfile();
                context.UserProfiles.Add(userProfile);
                await context.SaveChangesAsync();
                return;
            }

            var yesterdayRecord = await context.DailyStudyRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.StudyDate.Date == yesterday);

            if (yesterdayRecord == null)
            {
                userProfile.CurrentStreak = 0;
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateDailyStudyRecordAsync(int correctCount, int wrongCount, TimeSpan duration, int proficientWords, int nonProficientWords)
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
                    WrongCount = wrongCount,
                    VocabulariesAdded = 0,
                    ProficientWordsCount = proficientWords,
                    NonProficientWordsCount = nonProficientWords
                };
                context.DailyStudyRecords.Add(todayRecord);

                var userProfile = await context.UserProfiles.FirstOrDefaultAsync();
                if (userProfile == null)
                {
                    userProfile = new UserProfile();
                    context.UserProfiles.Add(userProfile);
                }

                userProfile.CurrentStreak++;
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
                todayRecord.ProficientWordsCount += proficientWords;
                todayRecord.NonProficientWordsCount += nonProficientWords;
            }

            await context.SaveChangesAsync();
        }
    }
}
