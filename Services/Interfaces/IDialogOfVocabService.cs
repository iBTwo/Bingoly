using Bingoly.Assets;
using Bingoly.Models;
using System.Collections.ObjectModel;

namespace Bingoly.Services.Interfaces
{
    public interface IDialogOfVocabService
    {
        IEnumerable<CefrItem> GetCefr();
        IEnumerable<TypeOfWord> GetTypeOfWord();
        string ToggleCefr(CefrItem item, ObservableCollection<CefrItem> CefrList);
        string ToggleTypeOfWord(TypeOfWord item, HashSet<string> selectedTypeSet);
        Task<VocabularyItemDetailDTO?> AddVocabularyAsync(string englishWord, string vietnameseWord, string? pronunciation, string? cefr, string? typeOfWords, string? note, string? searhText, ValidateVocabulary error);
        Task<(string?, string?, bool)> CallAPI(string englishWord, CancellationToken cancellationToken = default);
        (string?, bool) CallJson(string englishWord);
        Task<VocabularyItemDetailDTO?> UpdateVocabularyAsync(int vocabularyId, string vietnameseWord, string? pronunciation, string? cefr, string? typeOfWords, string? note, string? searhText, ValidateVocabulary error);
        Task<string?> TranslateToVietnamese(string englishWord, CancellationToken cancellationToken = default);
    }
}