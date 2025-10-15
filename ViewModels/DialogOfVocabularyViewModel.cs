using Bingoly.Assets;
using Bingoly.Models;
using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;


namespace Bingoly.ViewModels
{
    public partial class DialogOfVocabularyViewModel : ObservableObject
    {
        private Action<VocabularyItemDetailDTO?> _callback;
        private CancellationTokenSource? _debounce;

        private readonly IDialogOfVocabService _DialogOfVocab;
        private readonly IShowDialogService _ShowDialogService;
        private readonly ICategoryService _CategoryService;
        private readonly EstablishViewModel _establishViewModel;

        public string? Title { get; set; }
        public string? Icon { get; set; }

        public ObservableCollection<CefrItem> CefrList { get; }
        public ObservableCollection<TypeOfWord> TypeOfWord { get; }

        private readonly HashSet<string> selectedTypeSet = new();

        [ObservableProperty]
        private DialogOfCategoryViewModel? dialogOfCategoryViewModel;


        public ObservableCollection<Category> CategoryList { get; } = new();

        private int skip = 0;
        private int take = 10;
        private bool hasMoreData = true;
        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private string? searchText;

        public int VocabularyId;
        [ObservableProperty]
        private string englishWord = string.Empty;
        [ObservableProperty]
        private string vietnameseWord = string.Empty;
        [ObservableProperty]
        private string? pronunciation;
        public string? SelectedCefr { get; set; }
        public string? SelectedTypeOfWords { get; set; }
        [ObservableProperty]
        private string? note;

        [ObservableProperty]
        private bool isEditMode;
        public string? CacheEnglishWord;

        public ValidateVocabulary Error { get; } = new();

        public DialogOfVocabularyViewModel
        (
            Action<VocabularyItemDetailDTO?> callback,
            IDialogOfVocabService dialogOfVocab,
            IShowDialogService showDialogService,
            ICategoryService categoryService,
            EstablishViewModel establishViewModel
        )
        {
            _callback = callback;
            _DialogOfVocab = dialogOfVocab;
            _ShowDialogService = showDialogService;
            _CategoryService = categoryService;
            _establishViewModel = establishViewModel;

            CefrList = new ObservableCollection<CefrItem>(_DialogOfVocab.GetCefr());
            TypeOfWord = new ObservableCollection<TypeOfWord>(_DialogOfVocab.GetTypeOfWord());

            System.Diagnostics.Debug.WriteLine("----------------------Create DialogOfVocabularyViewModel----------------------");
        }

        ~DialogOfVocabularyViewModel()
        {
            System.Diagnostics.Debug.WriteLine("----------------------GC đã thu hồi DialogOfVocabularyViewModel----------------------");
        }


        [RelayCommand]
        private async Task Get_Pronunciation_TypeOfWord_CEFR()
        {
            System.Diagnostics.Debug.WriteLine("call api ....");
            var trimmedWord = EnglishWord.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(trimmedWord) || trimmedWord.Equals(CacheEnglishWord, StringComparison.OrdinalIgnoreCase))
            {
                System.Diagnostics.Debug.WriteLine("không chạy");
                return;
            }
            System.Diagnostics.Debug.WriteLine("chạy");
            CacheEnglishWord = trimmedWord;

            if (_establishViewModel.AutoFillPronunciation || _establishViewModel.AutoFillWordType)
            {
                var (pronunciation, typeOfWords, isNetworkError) = await _DialogOfVocab.CallAPI(trimmedWord);

                if (isNetworkError)
                {
                    Note = "Internet connection required for autofill pronunciation and Type of Word";
                }

                if (_establishViewModel.AutoFillPronunciation)
                {
                    Pronunciation = pronunciation;
                }

                if (_establishViewModel.AutoFillWordType)
                {
                    foreach (var xuanly in TypeOfWord)
                    {
                        xuanly.IsSelected = false;
                    }
                    selectedTypeSet.Clear();
                    SelectedTypeOfWords = null;

                    if (!string.IsNullOrEmpty(typeOfWords))
                    {
                        var parts = typeOfWords.Split(", ", StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            var Item = TypeOfWord.FirstOrDefault(xuanly => xuanly.Type!.Equals(part, StringComparison.OrdinalIgnoreCase));
                            if (Item != null && !Item.IsSelected)
                            {
                                SelectTypeOfWord(Item);
                            }
                        }
                    }
                }
            }

            if (_establishViewModel.AutoFillCefrLevel)
            {
                foreach (var xuanly in CefrList)
                {
                    xuanly.IsSelected = false;
                }
                SelectedCefr = null;

                var (cefr, isJsonError) = _DialogOfVocab.CallJson(trimmedWord);

                if (isJsonError)
                {
                    Note = "Error in JSON autofill file for CEFR";
                    return;
                }

                if (!string.IsNullOrEmpty(cefr))
                {
                    var CerfrItem = CefrList.FirstOrDefault(xuanly => xuanly.CEFR!.Equals(cefr));

                    CerfrItem!.IsSelected = true;
                    SelectedCefr = CerfrItem.CEFR;
                }
            }
        }

        [RelayCommand]
        private async Task SaveVocabulary()
        {
            var result = new VocabularyItemDetailDTO();

            if (VocabularyId == 0)
            {
                // Add new vocabulary
                System.Diagnostics.Debug.WriteLine("Add new vocabulary");
                result = await _DialogOfVocab.AddVocabularyAsync(EnglishWord, VietnameseWord, Pronunciation, SelectedCefr, SelectedTypeOfWords, Note, SearchText, Error);
            }
            else
            {
                // Update existing vocabulary  
                System.Diagnostics.Debug.WriteLine("update vocabulary id: " + VocabularyId);
                result = await _DialogOfVocab.UpdateVocabularyAsync(VocabularyId, VietnameseWord, Pronunciation, SelectedCefr, SelectedTypeOfWords, Note, SearchText, Error);
            }
            if (result != null)
            {
                _callback.Invoke(result);
                _callback = null!;
                _debounce?.Cancel();
                _debounce?.Dispose();
                _debounce = null;
            }
        }

        [RelayCommand]
        private void ClearFormVocab()
        {
            EnglishWord = string.Empty;
            VietnameseWord = string.Empty;
            Pronunciation = null;
            SelectedCefr = null;
            SelectedTypeOfWords = null;
            Note = string.Empty;
            SearchText = null;
            Error.ErrorEnglish = null;
            Error.ErrorVietnamese = null;
            Error.ErrorPronunciation = null;
            Error.ErrorCategory = null;
            CacheEnglishWord = null;

            foreach (var typeItem in TypeOfWord)
            {
                typeItem.IsSelected = false;
            }

            foreach (var cefr in CefrList)
            {
                cefr.IsSelected = false;
            }
        }


        partial void OnSearchTextChanged(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Error.ErrorCategory = string.Empty;
            }
            _debounce?.Cancel();
            _debounce?.Dispose();
            _debounce = new CancellationTokenSource();

            _ = DebounceSearchText(value, _debounce.Token);
        }

        private async Task DebounceSearchText(string? value, CancellationToken cancel)
        {

            await Task.Delay(500, cancel);

            if (!cancel.IsCancellationRequested)
            {

                hasMoreData = true;

                for (int i = CategoryList.Count - 1; i >= 0; i--)
                {
                    if (!CategoryList[i].CategoryName.Equals(SearchText, StringComparison.OrdinalIgnoreCase))
                    {
                        CategoryList.RemoveAt(i);
                    }
                }
                skip = CategoryList.Count;

                await GetCategoriesName(value);
            }
        }

        [RelayCommand]
        private async Task GetCategoriesName(string? value)
        {
            if (IsLoading || !hasMoreData)
            {
                return;
            }
            IsLoading = true;
            try
            {
                var newItems = await _CategoryService.GetAllCategoriesAsync(skip, take, SearchText);
                var itemsList = newItems.ToList();

                if (itemsList.Count == 0)
                {
                    hasMoreData = false;
                    return;
                }
                if (itemsList.Count < take)
                {
                    hasMoreData = false;
                }
                foreach (var item in itemsList)
                {
                    if (!CategoryList.Any(c => c.CategoryId == item.CategoryId))
                    {
                        CategoryList.Add(item);
                    }
                }
                skip += take;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Error loading categories.");
            }
            finally
            {
                IsLoading = false;
            }
        }

        // 4. open dialog category
        [RelayCommand]
        private void OpenDialogCategory()
        {
            DialogOfCategoryViewModel = _ShowDialogService.ShowDialogCategory((newCategory) =>
            {
                DialogOfCategoryViewModel = null;

                if (newCategory != null)
                {
                    CategoryList.Insert(0, newCategory);
                }
            });
        }

        // 3.Select Type of word
        [RelayCommand]
        public void SelectTypeOfWord(TypeOfWord item)
        {
            SelectedTypeOfWords = _DialogOfVocab.ToggleTypeOfWord(item, selectedTypeSet);
        }

        // 2.Select CEFR item
        [RelayCommand]
        public void SelectCefr(CefrItem item)
        {
            SelectedCefr = _DialogOfVocab.ToggleCefr(item, CefrList);
        }

        // Auto-capitalize first letter of English word
        partial void OnEnglishWordChanged(string value)
        {
            if (_establishViewModel.AutoCapitalizeEnglish && !string.IsNullOrEmpty(value) && value.Length > 0)
            {
                var firstChar = value[0];
                if (char.IsLower(firstChar))
                {
                    EnglishWord = char.ToUpper(firstChar) + value.Substring(1);
                }
            }
        }

        // Auto-capitalize first letter of Vietnamese word
        partial void OnVietnameseWordChanged(string value)
        {
            if (_establishViewModel.AutoCapitalizeVietnamese && !string.IsNullOrEmpty(value) && value.Length > 0)
            {
                var firstChar = value[0];
                if (char.IsLower(firstChar))
                {
                    VietnameseWord = char.ToUpper(firstChar) + value.Substring(1);
                }
            }
        }

        // 1. close dialog
        [RelayCommand]
        private void CloseDialogVocab()
        {
            _debounce?.Cancel();
            _debounce?.Dispose();
            _debounce = null;
            _callback?.Invoke(null);
            _callback = null!;
        }


    }
}
