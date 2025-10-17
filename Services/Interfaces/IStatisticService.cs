using Bingoly.Models;

namespace Bingoly.Services.Interfaces
{
    public interface IStatisticService
    {
        Task<(int Total, int Proficient)> GetVocabularyStatisticsAsync();
        Task<(int CurrentStreak, int LongestStreak, int TotalStudyHours)> GetStreakStatisticsAsync();
        Task<bool> HasStudiedTodayAsync();
        Task CheckAndResetStreakAsync();
        Task UpdateDailyStudyRecordAsync(int correctCount, int wrongCount, TimeSpan duration);
        Task<(int GoalMinutes, double ActualMinutes, int GoalProficient, int ActualProficient, int GoalNonProficient, int ActualNonProficient, int CorrectCount, int WrongCount)> GetDailyGoalProgressAsync();
        Task<(int A1, int A2, int B1, int B2, int C1, int C2, int Unknown)> GetCefrStatisticsAsync();
        Task<(int Noun, int Verb, int Adjective, int Adverb, int Unknown)> GetWordTypeStatisticsAsync();
        Task<IEnumerable<(DateTime Date, int Count)>> GetLast7DaysVocabularyAdditionsAsync();
        Task<double[]> GetAllAccuracyRatesAsync();
        Task<Dictionary<int, DailyStudyRecord>> GetMonthlyStudyRecordsAsync(int year, int month);
    }
}
