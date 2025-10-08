namespace Bingoly.Services.Interfaces
{
    public interface IStatisticService
    {
        Task<(int Total, int Proficient)> GetVocabularyStatisticsAsync();
        Task<(int CurrentStreak, int LongestStreak, int TotalStudyHours, TimeSpan TodayDuration)> GetStreakStatisticsAsync();
        Task<bool> HasStudiedTodayAsync();
        Task CheckAndResetStreakAsync();
        Task UpdateDailyStudyRecordAsync(int correctCount, int wrongCount, TimeSpan duration);
    }
}
