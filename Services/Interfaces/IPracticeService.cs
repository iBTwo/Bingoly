using Bingoly.Assets;

namespace Bingoly.Services.Interfaces
{
    public record PracticeStatistics(
        int BelowProficient,
        int Favorite,
        int Categories,
        int Proficient,
        int NewToday,
        int Wrong,
        int PracticedToday
    );

    public interface IPracticeService
    {
        Task<PracticeStatistics> GetPracticeStatisticsAsync();
        Task<(int BelowProficient, int Proficient, int Wrong, int PracticedToday)> GetPracticeCountUpdateAsync();
        Task<IEnumerable<WordDTO>> Case1(int quantity);
        Task<IEnumerable<WordDTO>> Case2(int quantity);
        Task<IEnumerable<WordDTO>> Case3(int quantity);
        Task<IEnumerable<WordDTO>> Case4(int quantity);
        Task<IEnumerable<WordDTO>> Case6(int quantity);
        Task<IEnumerable<WordDTO>> GetProficientWordsAsync(int quantity);
        Task<IEnumerable<WordDTO>> GetFavoriteWordsAsync();
        Task<IEnumerable<WordDTO>> GetNewWordsAsync();
        Task<IEnumerable<WordDTO>> GetCategoryWordsAsync(int categoryId);
        Task<IEnumerable<WordDTO>> GetWrongWordsAsync(int quantity);
        Task UpdateVocabularyStatsAsync(int vocabularyId, bool isCorrect, string mode, double scoreChange);
        Task<IEnumerable<string>> GetRandomVietnameseWordsAsync(int quantity, string excludeWord);
    }
}
