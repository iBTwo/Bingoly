namespace Bingoly.Services.Interfaces
{
    public interface IPracticeService
    {
        Task<int> CountVocabulariesBelowProficientAsync();
        Task<int> CountVocabulariesFavoriteAsync();
        Task<int> CountCategoryAsync();
        Task<int> CountVocabularyProficientAsync();
        Task<int> CountVocabularyNewAsync();
    }
}
