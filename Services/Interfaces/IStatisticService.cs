namespace Bingoly.Services.Interfaces
{
    public interface IStatisticService
    {
        Task<(int Total, int Proficient)> GetVocabularyStatisticsAsync();
        Task CheckAndResetStreakAsync();
        Task UpdateDailyStudyRecordAsync(int correctCount, int wrongCount, TimeSpan duration, int proficientWords, int nonProficientWords);
    }
}
