using Bingoly.Assets;
using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;

namespace Bingoly.Services.Implementations
{
    public class DialogOfVocabService : IDialogOfVocabService
    {
        // 1. get all CEFR levels
        public IEnumerable<CefrItem> GetCefr()
        {
            return Enum.GetValues<CEFR>().Select(level =>
            {
                return new CefrItem
                {
                    CEFR = level.ToString(),
                    Color = GetColorBy_CEFR(level),
                };
            });
        }

        // 2. get all types of words
        public IEnumerable<TypeOfWord> GetTypeOfWord()
        {
            return Enum.GetValues<VocabularyType>().Select(type =>
            {
                return new TypeOfWord
                {
                    Type = type.ToString(),
                    Color = GetColorBy_TypeOfWord(type),
                };
            });
        }

        // 3. toggle CEFR item selection
        public string ToggleCefr(CefrItem item, ObservableCollection<CefrItem> CefrList)
        {
            if (item.IsSelected)
            {
                // Nếu đã chọn rồi, thì bỏ chọn
                item.IsSelected = false;
                return null!;
            }
            else
            {
                // Bỏ chọn tất cả trước
                foreach (var x in CefrList)
                {
                    x.IsSelected = false;
                }

                // Chọn item mới
                item.IsSelected = true;
                return item.CEFR!;
            }

        }

        //4 . toggle type of word selection
        public string ToggleTypeOfWord(TypeOfWord item, HashSet<string> selectedTypeSet)
        {
            if (item.IsSelected)
            {
                item.IsSelected = false;
                selectedTypeSet.Remove(item.Type!);
            }
            else
            {
                item.IsSelected = true;
                selectedTypeSet.Add(item.Type!);
            }

            // Sắp xếp lại theo thứ tự chuẩn
            var order = new[] { VocabularyType.Noun.ToString(), VocabularyType.Verb.ToString(), VocabularyType.Adjective.ToString(), VocabularyType.Adverb.ToString() };

            return string.Join(", ", selectedTypeSet.OrderBy(index => Array.IndexOf(order, index)));
        }


        // function to get color by type of word
        private string GetColorBy_TypeOfWord(VocabularyType type) => type switch
        {
            VocabularyType.Noun => "#0074D9",
            VocabularyType.Verb => "#0E8D1C",
            VocabularyType.Adjective => "#7509B3",
            VocabularyType.Adverb => "#965D0E",
            _ => "#FFFFFF"
        };


        // function to get color by CEFR level
        public string GetColorBy_CEFR(CEFR level)
        {
            return level switch
            {
                CEFR.A1 => "#1857B4",
                CEFR.A2 => "#0F9273",
                CEFR.B1 => "#AFAA05",
                CEFR.B2 => "#B44A13",
                CEFR.C1 => "#81185E",
                CEFR.C2 => "#8F0B0B",
                _ => "#FFFFFF"
            };
        }

        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly ICategoryService _CategoryService;
        private static readonly HttpClient _httpClient = new HttpClient();
        private static readonly Lazy<Dictionary<string, string>> _cefrDict = new(() => LoadCefrData());

        private static Dictionary<string, string> LoadCefrData()
        {
            //Cách 1: var response = File.ReadAllText("c:\\users\\mc tech\\downloads\\data.json");

            // Cách 2: Đọc từ tài nguyên nhúng
            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream("Bingoly.Assets.Data.json");
            using var reader = new StreamReader(stream!);
            string response = reader.ReadToEnd();

            using var json = JsonDocument.Parse(response);

            var Dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var lookup in json.RootElement.EnumerateArray())
            {
                string word = lookup.GetProperty("word").GetString()!;
                string cefr = lookup.GetProperty("cefr").GetString()!;
                Dict[word] = cefr;
            }
            return Dict;
        }


        public DialogOfVocabService(IDbContextFactory<ApplicationDbContext> contextFactory, ICategoryService categoryService)
        {
            _contextFactory = contextFactory;
            _CategoryService = categoryService;
        }

        public (string?, bool) CallJson(string englishWord)
        {
            try
            {
                return (_cefrDict.Value.TryGetValue(englishWord, out var cefrLevel) ? cefrLevel : null, false);
            }
            catch 
            {
                return (null, true);
            }
        }

        public async Task<(string?, string?, bool)> CallAPI(string englishWord, CancellationToken cancellationToken = default)
        {
            string? pronunciation = null;
            string? typeOfWords = null;
            bool isNetworkError = false;
            try
            {
                var response = await _httpClient.GetAsync($"https://api.dictionaryapi.dev/api/v2/entries/en/{englishWord}", cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync(cancellationToken);

                    using var json = JsonDocument.Parse(content);

                    var partOfSpeechList = new List<string>();

                    foreach (var word in json.RootElement.EnumerateArray())
                    {
                        if (pronunciation == null && word.TryGetProperty("phonetics", out var phonetics))
                        {
                            foreach (var phonetic in phonetics.EnumerateArray())
                            {
                                if (phonetic.TryGetProperty("text", out var textElement))
                                {
                                    pronunciation = textElement.GetString();
                                    if (!string.IsNullOrEmpty(pronunciation))
                                        break;
                                }
                            }
                        }

                        if (word.TryGetProperty("meanings", out var meanings))
                        {
                            foreach (var meaning in meanings.EnumerateArray())
                            {
                                if (meaning.TryGetProperty("partOfSpeech", out var posElement))
                                {
                                    var pos = posElement.GetString();

                                    if (pos == "noun" || pos == "verb" || pos == "adjective" || pos == "adverb")
                                    {
                                        if (!partOfSpeechList.Contains(pos))
                                        {
                                            partOfSpeechList.Add(pos);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (partOfSpeechList.Count > 0)
                    {
                        typeOfWords = string.Join(", ", partOfSpeechList);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Request was cancelled, rethrow to let caller handle
                throw;
            }
            catch 
            {
                isNetworkError = true;
            }
            return (pronunciation, typeOfWords, isNetworkError);
        }

        public async Task<string?> TranslateToVietnamese(string englishWord, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.GetAsync($"https://api.mymemory.translated.net/get?q={englishWord}&langpair=en|vi", cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                using var json = JsonDocument.Parse(content);

                return json.RootElement.GetProperty("responseData").GetProperty("translatedText").GetString();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return null;
            }
        }

        private void ClearError(ValidateVocabulary error)
        {
            error.ErrorEnglish = null;
            error.ErrorVietnamese = null;
            error.ErrorPronunciation = null;
            error.ErrorCategory = null;
        }

        public async Task<VocabularyItemDetailDTO?> AddVocabularyAsync(string englishWord, string vietnameseWord, string? pronunciation, string? cefr, string? typeOfWords, string? note, string? searhText, ValidateVocabulary error)
        {
            ClearError(error);

            englishWord = englishWord.Trim();
            vietnameseWord = vietnameseWord.Trim();
            pronunciation = pronunciation?.Trim();
            note = note?.Trim();
            searhText = searhText?.Trim();

            bool isError = false;

            if (string.IsNullOrWhiteSpace(englishWord))
            {
                error.ErrorEnglish = "Nhập tiếng anh đi";
                isError = true;
            }
            else if (englishWord.Length > 50)
            {
                error.ErrorEnglish = "Làm gì có từ dài như này :) giỡn mặt hả";
                isError = true;
            }

            if (string.IsNullOrWhiteSpace(vietnameseWord))
            {
                error.ErrorVietnamese = "Nhập tiếng việt đi";
                isError = true;
            }
            else if (vietnameseWord.Length > 100)
            {
                error.ErrorVietnamese = "thôi ní, viết ngắn lại học cho dễ";
                isError = true;
            }

            if (pronunciation?.Length > 100)
            {
                error.ErrorPronunciation = "Phát âm dài quá, nhập ngắn lại đi";
                isError = true;
            }

            if (isError)
            {
                return null;
            }

            try
            {
                using var context = _contextFactory.CreateDbContext();
                if (await context.Vocabularies.AsNoTracking().AnyAsync(xuanly => EF.Functions.Collate(xuanly.EnglishWord, "NOCASE") == englishWord))
                {
                    error.ErrorEnglish = "Từ này đã có trong từ điển rồi";
                    return null;
                }
                int? categoryId = null;
                if (!string.IsNullOrWhiteSpace(searhText))
                {
                    categoryId = await _CategoryService.GetCategoryIdByNameAsync(searhText!);
                    if (categoryId == null)
                    {
                        error.ErrorCategory = "Không có thể loại này";
                        return null;
                    }
                }
                var newvocabulary = new Vocabulary
                {
                    EnglishWord = englishWord,
                    VietnameseWord = vietnameseWord,
                    Pronunciation = string.IsNullOrWhiteSpace(pronunciation) ? "unknown" : pronunciation,
                    CategoryId = categoryId,
                    CefrLevel = cefr ?? "-",
                    WordType = string.IsNullOrWhiteSpace(typeOfWords) ? "-" : typeOfWords,
                    Note = note
                };

                context.Vocabularies.Add(newvocabulary);
                await context.SaveChangesAsync();

                return new VocabularyItemDetailDTO
                {
                    VocabularyId = newvocabulary.VocabularyId,
                    EnglishWord = newvocabulary.EnglishWord,
                    VietnameseWord = newvocabulary.VietnameseWord,
                    Pronunciation = newvocabulary.Pronunciation,
                    WordType = newvocabulary.WordType,
                    CefrLevel = newvocabulary.CefrLevel,
                    CorrectCount = newvocabulary.CorrectCount,
                    WrongCount = newvocabulary.WrongCount,
                    IsFavorite = newvocabulary.IsFavorite,
                    TotalStudyCount = newvocabulary.TotalStudyCount
                };
            }
            catch
            {
                return null;
            }

        }

        public async Task<VocabularyItemDetailDTO?> UpdateVocabularyAsync(int vocabularyId, string vietnameseWord, string? pronunciation, string? cefr, string? typeOfWords, string? note, string? searhText, ValidateVocabulary error)
        {
            ClearError(error);

            vietnameseWord = vietnameseWord.Trim();
            pronunciation = pronunciation?.Trim();
            note = note?.Trim();
            searhText = searhText?.Trim();

            bool isError = false;

            if (string.IsNullOrWhiteSpace(vietnameseWord))
            {
                error.ErrorVietnamese = "Nhập tiếng việt đi";
                isError = true;
            }
            else if (vietnameseWord.Length > 100)
            {
                error.ErrorVietnamese = "thôi ní, viết ngắn lại học cho dễ";
                isError = true;
            }

            if (pronunciation?.Length > 100)
            {
                error.ErrorPronunciation = "Phát âm dài quá, nhập ngắn lại đi";
                isError = true;
            }

            if (isError)
            {
                return null;
            }

            try
            {
                int? categoryId = null;
                if (!string.IsNullOrWhiteSpace(searhText))
                {
                    categoryId = await _CategoryService.GetCategoryIdByNameAsync(searhText!);
                    if (categoryId == null)
                    {
                        error.ErrorCategory = "Không có thể loại này";
                        return null;
                    }
                }
                using var context = _contextFactory.CreateDbContext();
                var updateVocabulary = await context.Vocabularies.FindAsync(vocabularyId);
                if (updateVocabulary != null)
                {
                    updateVocabulary.VietnameseWord = vietnameseWord;
                    updateVocabulary.Pronunciation = string.IsNullOrWhiteSpace(pronunciation) ? "unknown" : pronunciation;
                    updateVocabulary.CategoryId = categoryId;
                    updateVocabulary.CefrLevel = cefr ?? "-";
                    updateVocabulary.WordType = string.IsNullOrWhiteSpace(typeOfWords) ? "-" : typeOfWords;
                    updateVocabulary.Note = note;
                }

                await context.SaveChangesAsync();

                return new VocabularyItemDetailDTO
                {
                    VocabularyId = updateVocabulary!.VocabularyId,
                    EnglishWord = updateVocabulary.EnglishWord,
                    VietnameseWord = updateVocabulary.VietnameseWord,
                    Pronunciation = updateVocabulary.Pronunciation,
                    WordType = updateVocabulary.WordType,
                    CefrLevel = updateVocabulary.CefrLevel,
                    CorrectCount = updateVocabulary.CorrectCount,
                    WrongCount = updateVocabulary.WrongCount,
                    IsFavorite = updateVocabulary.IsFavorite,
                    TotalStudyCount = updateVocabulary.TotalStudyCount,
                    CreatedDate = updateVocabulary.CreatedDate,
                    LastPracticedDate = updateVocabulary.LastPracticedDate,
                    CategoryName = await _CategoryService.GetCategoryNameByIdAsync(updateVocabulary.CategoryId) ?? "Unknown",
                    Note = updateVocabulary.Note,
                };
            }
            catch
            {
                return null;
            }
        }

    }
}
