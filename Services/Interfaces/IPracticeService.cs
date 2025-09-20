namespace Bingoly.Services.Interfaces
{
    public record PracticeStatistics(
        int BelowProficient,
        int Favorite,
        int Categories,
        int Proficient,
        int NewToday
    );

    public interface IPracticeService
    {
        Task<PracticeStatistics> GetPracticeStatisticsAsync();
    }
}
