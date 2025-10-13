using Bingoly.Assets;
using Bingoly.Models;
using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView.Extensions;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;
namespace Bingoly.ViewModels
{
    public partial class VocabularyViewModel : ObservableObject
    {
        private readonly IShowDialogService _showDialogService;
        private readonly IVocabularyService _vocabularyService;
        private readonly IVoiceService _voiceService;
        private readonly ICategoryService _categoryService;

        [ObservableProperty]
        private DialogOfVocabularyViewModel? dialogOfVocabularyViewModel;

        [ObservableProperty]
        private DialogConfirmViewModel? dialogConfirmViewModel;

        public ObservableCollection<VocabularyItemDTO> VocabularyList { get; } = new();

        private int skip = 0;
        private int take = 20;
        private bool isLoading = false;
        private bool hasMoreData = true;

        [ObservableProperty]
        private VocabularyItemDetailDTO? vocabularyDetail;

        [ObservableProperty]
        private IEnumerable<ISeries>? series;

        public string SearchText { get; set; } = string.Empty;
        [ObservableProperty]
        private string currentSearchText = string.Empty;

        [ObservableProperty]
        private bool isInitialLoading = true;

        public ObservableCollection<Category> CategoryList { get; } = new();

        private int skip2 = 0;
        private int take2 = 10;
        [ObservableProperty]
        private bool isLoading2 = false;
        private bool hasMoreData2 = true;

        [ObservableProperty]
        private string? searchText2 = string.Empty;

        private CancellationTokenSource? _debounce;


        [ObservableProperty]
        private string? filterCefr = "Tất cả CEFR";
        [ObservableProperty]
        private string? filterTypeOfWord = "Tất cả loại từ";
        [ObservableProperty]
        private string? filterStatus = "Tất cả trạng thái";
        private int CategoryId;

        private VocabularyItemDTO? _lastSelectedItem;

        public VocabularyViewModel(IShowDialogService showDialogService, IVocabularyService vocabularyService, IVoiceService voiceService, ICategoryService categoryService)
        {
            System.Diagnostics.Debug.WriteLine("111111111111111111111111111_VocabularyViewModel1 created_111111111111111111111111111");

            _showDialogService = showDialogService;
            _vocabularyService = vocabularyService;
            _voiceService = voiceService;
            _categoryService = categoryService;
        }

        private void DisposeSeries()
        {
            if (Series == null) return;

            foreach (var s in Series)
            {
                if (s is LiveChartsCore.SkiaSharpView.PieSeries<double> pie)
                {
                    (pie.Fill as IDisposable)?.Dispose();
                    (pie.DataLabelsPaint as IDisposable)?.Dispose();
                }
            }
        }

        private void SetSelected(VocabularyItemDTO item)
        {
            if (_lastSelectedItem != null)
            {
                _lastSelectedItem.IsSelected = false;
            }

            item.IsSelected = true;
            _lastSelectedItem = item;
        }

        [RelayCommand]
        private async Task FilterCategory(int categoryid)
        {
            CategoryId = categoryid;
            VocabularyList.Clear();
            skip = 0;
            isLoading = false;
            hasMoreData = true;
            IsInitialLoading = true;
            await LazyLoadingGetVocabularies();
        }

        partial void OnFilterCefrChanged(string? value)
        {
            VocabularyList.Clear();
            skip = 0;
            isLoading = false;
            hasMoreData = true;
            IsInitialLoading = true;
            _ = LazyLoadingGetVocabularies();
        }

        partial void OnFilterTypeOfWordChanged(string? value)
        {
            VocabularyList.Clear();
            skip = 0;
            isLoading = false;
            hasMoreData = true;
            IsInitialLoading = true;
            _ = LazyLoadingGetVocabularies();
        }

        partial void OnFilterStatusChanged(string? value)
        {
            VocabularyList.Clear();
            skip = 0;
            isLoading = false;
            hasMoreData = true;
            IsInitialLoading = true;
            _ = LazyLoadingGetVocabularies();
        }

        partial void OnSearchText2Changed(string? value)
        {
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

                hasMoreData2 = true;

                for (int i = CategoryList.Count - 1; i >= 0; i--)
                {
                    if (!CategoryList[i].CategoryName.Equals(SearchText2, StringComparison.OrdinalIgnoreCase))
                    {
                        CategoryList.RemoveAt(i);
                    }
                }
                skip2 = CategoryList.Count;

                await GetCategoriesName(value);
            }
        }

        [RelayCommand]
        private async Task GetCategoriesName(string? value)
        {
            if (IsLoading2 || !hasMoreData2)
            {
                return;
            }
            IsLoading2 = true;
            try
            {
                var newItems = await _categoryService.GetAllCategoriesAsync(skip2, take2, SearchText2);
                var itemsList = newItems.ToList();

                if (itemsList.Count == 0)
                {
                    hasMoreData2 = false;
                    return;
                }
                if (itemsList.Count < take2)
                {
                    hasMoreData2 = false;
                }

                if (skip2 == 0 && string.IsNullOrEmpty(SearchText2))
                {
                    var allCategoriesItem = new Category
                    {
                        CategoryId = 0,
                        CategoryName = "Tất cả thể loại"
                    };
                    CategoryList.Insert(0, allCategoriesItem);
                }

                foreach (var item in itemsList)
                {
                    if (!CategoryList.Any(c => c.CategoryId == item.CategoryId))
                    {
                        CategoryList.Add(item);
                    }
                }
                skip2 += take2;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Error loading categories.");
            }
            finally
            {
                IsLoading2 = false;
            }
        }


        [RelayCommand]
        private async Task SearchWord()
        {
            SearchText = SearchText.Trim();

            if (SearchText == CurrentSearchText)
            {
                return;
            }

            CurrentSearchText = SearchText;
            VocabularyList.Clear();
            skip = 0;
            isLoading = false;
            hasMoreData = true;
            IsInitialLoading = true; // Reset khi search mới
            await LazyLoadingGetVocabularies();
        }

        [RelayCommand]
        private void OpenDialogVocab(VocabularyItemDetailDTO item)
        {
            if (item == null)
            {
                DialogOfVocabularyViewModel = _showDialogService.ShowDialogVocab("/Assets/Images/plus.png", "Thêm từ vựng",
                (newVocab) =>
                {
                    DialogOfVocabularyViewModel = null;
                    if (newVocab != null)
                    {
                        VocabularyList.Insert(0, newVocab);
                    }
                });
                DialogOfVocabularyViewModel.IsEditMode = true;
            }
            else
            {
                DialogOfVocabularyViewModel = _showDialogService.ShowDialogVocab("/Assets/Images/Edit.png", "Chỉnh sửa từ vựng",
                (editVocab) =>
                {
                    DialogOfVocabularyViewModel = null;
                    if (editVocab != null)
                    {
                        for (int i = 0; i < VocabularyList.Count; i++)
                        {
                            if (VocabularyList[i].VocabularyId == editVocab.VocabularyId)
                            {
                                VocabularyList[i] = editVocab;
                                break;
                            }
                        }

                        VocabularyDetail = editVocab;
                    }
                });
                DialogOfVocabularyViewModel.IsEditMode = false;

                // binding data to dialog
                DialogOfVocabularyViewModel.VocabularyId = item.VocabularyId;
                DialogOfVocabularyViewModel.EnglishWord = item.EnglishWord!;
                DialogOfVocabularyViewModel.VietnameseWord = item.VietnameseWord!;
                DialogOfVocabularyViewModel.Pronunciation = item.Pronunciation!;
                DialogOfVocabularyViewModel.Note = item.Note!;
                DialogOfVocabularyViewModel.SearchText = item.CategoryName == "Unknown" ? string.Empty : item.CategoryName;
                DialogOfVocabularyViewModel.CacheEnglishWord = item.EnglishWord!;

                // Set CEFR
                var cefrItem = DialogOfVocabularyViewModel.CefrList.FirstOrDefault(c => c.CEFR == item.CefrLevel);
                if (cefrItem != null)
                {
                    DialogOfVocabularyViewModel.SelectCefr(cefrItem);
                }

                // Set TypeOfWord
                var wordTypes = item.WordType!.Split(", ", StringSplitOptions.RemoveEmptyEntries);
                foreach (var xuanly in wordTypes)
                {
                    var typeItem = DialogOfVocabularyViewModel.TypeOfWord.FirstOrDefault(t => t.Type!.Equals(xuanly));

                    if (typeItem != null)
                    {
                        DialogOfVocabularyViewModel.SelectTypeOfWord(typeItem);
                    }
                }
            }
        }

        [RelayCommand]
        private void Delete()
        {
            System.Diagnostics.Debug.WriteLine("Delete Vocabulary");
            DialogConfirmViewModel = _showDialogService.ShowDialogConfirm(
            (deleteVocab) =>
            {
                DialogConfirmViewModel = null;
                if (deleteVocab != 0)
                {
                    var itemToRemove = VocabularyList.FirstOrDefault(xuanly => xuanly.VocabularyId == deleteVocab);
                    if (itemToRemove != null)
                    {
                        VocabularyList.Remove(itemToRemove);

                        // Auto-load more items if list has less than 10 items after deletion
                        if (VocabularyList.Count < 10 && hasMoreData && !isLoading)
                        {
                            _ = LazyLoadingGetVocabularies();
                        }
                    }
                    VocabularyDetail = null;
                    Series = null;
                }
            });

            // binding vocabularyid to delete
            DialogConfirmViewModel.VocabularyId = VocabularyDetail!.VocabularyId;
        }

        [RelayCommand]
        private void ClearVocabularyDetail()
        {
            VocabularyDetail = null;
            Series = null;
        }

        [RelayCommand]
        private async Task Detail(int vocabularyId)
        {
            var item = VocabularyList.FirstOrDefault(x => x.VocabularyId == vocabularyId);
            if (item != null) SetSelected(item);

            if (VocabularyDetail?.VocabularyId == vocabularyId)
            {
                System.Diagnostics.Debug.WriteLine("VocabularyDetail already loaded.");
                return;
            }
            DisposeSeries();
            VocabularyDetail = await _vocabularyService.GetVocabularyByIdAsync(vocabularyId);
            Series = GaugeGenerator.BuildSolidGauge(
                   new GaugeItem(VocabularyDetail!.Proficient, series =>
                   {
                       series.Fill = new RadialGradientPaint(
                       new SKColor[]
                       {
                            SKColor.Parse("#0CAF12"),
                            SKColor.Parse("#04FF0C")
                       });
                       series.DataLabelsSize = 28;
                       series.DataLabelsFormatter = point => $"{Math.Floor(point.Coordinate.PrimaryValue)}%";
                       series.DataLabelsPaint = new SolidColorPaint(SKColors.White)
                       {
                           SKTypeface = SKTypeface.FromFamilyName(null, SKFontStyle.Bold),
                           IsAntialias = true
                       };
                       series.DataLabelsPosition = PolarLabelsPosition.ChartCenter;
                       series.InnerRadius = 75;
                       series.CornerRadius = 0;
                       series.IsHoverable = false;
                   }),
           new GaugeItem(GaugeItem.Background, series =>
           {
               series.InnerRadius = 75;
               series.Fill = new SolidColorPaint(SKColor.Parse("#374151"));
           }));
        }

        [RelayCommand]
        private async Task Favorite(VocabularyItemDTO item)
        {
            SetSelected(item);

            var result = await _vocabularyService.UpdateFavoriteAsync(item.VocabularyId, item.IsFavorite);
            if (result.HasValue)
            {
                item.IsFavorite = result.Value;
                if (VocabularyDetail?.VocabularyId == item.VocabularyId)
                {
                    VocabularyDetail.IsFavorite = result.Value;
                }
            }
        }

        [RelayCommand]
        private void Sound(string englishWord)
        {
            var item = VocabularyList.FirstOrDefault(x => x.EnglishWord == englishWord);
            if (item != null) SetSelected(item);

            _voiceService.SpeakText(englishWord);
        }

        [RelayCommand]
        private async Task LazyLoadingGetVocabularies()
        {
            if (isLoading || !hasMoreData)
            {
                return;
            }
            isLoading = true;
            try
            {
                await Task.Delay(100);

                var newVocabularies = await _vocabularyService.GetAllVocabulariesAsync(skip, take, CurrentSearchText, FilterCefr, FilterTypeOfWord, FilterStatus, CategoryId);
                var itemList = newVocabularies.ToList();

                if (itemList.Count == 0)
                {
                    hasMoreData = false;
                    IsInitialLoading = false; // Load xong rồi
                    return;
                }
                foreach (var item in itemList)
                {
                    VocabularyList.Add(item);
                }
                skip += itemList.Count;
                hasMoreData = itemList.Count == take;
                IsInitialLoading = false; // Load xong rồi
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Error loading Vocabularies.");
                hasMoreData = false;
                IsInitialLoading = false; // Load xong rồi
            }
            finally
            {
                isLoading = false;
            }
        }

        [RelayCommand]
        public void OnNavigatedFrom()
        {
            VocabularyList.Clear();
            skip = 0;
            isLoading = false;
            hasMoreData = true;
            IsInitialLoading = true; // Reset khi navigate
            DisposeSeries();
            VocabularyDetail = null;
            Series = null;
            DialogOfVocabularyViewModel = null;
            DialogConfirmViewModel = null;
            CurrentSearchText = string.Empty;
            SearchText = string.Empty;
            CategoryList.Clear();
            skip2 = 0;
            IsLoading2 = false;
            hasMoreData2 = true;
            SearchText2 = string.Empty;
            _debounce?.Cancel();
            _debounce?.Dispose();
            _debounce = null;
            FilterCefr = "Tất cả CEFR";
            FilterTypeOfWord = "Tất cả loại từ";
            FilterStatus = "Tất cả trạng thái";
            CategoryId = 0;
        }
    }
}
