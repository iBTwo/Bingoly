using Bingoly.Assets;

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
        Task<IEnumerable<WordDTO>> Case1(int quantity);
        Task<IEnumerable<WordDTO>> Case2(int quantity);
        Task<IEnumerable<WordDTO>> Case3(int quantity);
        Task<IEnumerable<WordDTO>> Case4(int quantity);
        //Task<IEnumerable<WordDTO>> Case5(int quantity);
        Task<IEnumerable<WordDTO>> Case6(int quantity);
    }
}
