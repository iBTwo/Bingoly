using Bingoly.Assets;

namespace Bingoly.Services.Interfaces
{
    public interface IVocabularyService
    {
        Task<IEnumerable<VocabularyItemDTO>> GetAllVocabulariesAsync(int skip, int take, string? searchText, string? cefrFilter, string? wordTypeFilter, string? statusFilter, int categoryFilter);
        Task<bool?> UpdateFavoriteAsync(int vocabularyId, bool isFavorite);
        Task<VocabularyItemDetailDTO?> GetVocabularyByIdAsync(int vocabularyId);
        Task<int> DeleteVocabularyById(int vocabularyId);
        Task<int> GetVocabulariesWithCategoryCountAsync();
    }
}
