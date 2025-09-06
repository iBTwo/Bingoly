using Bingoly.Assets;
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

        [ObservableProperty]
        private DialogOfVocabularyViewModel? dialogOfVocabularyViewModel;

        [ObservableProperty]
        private DialogConfirmViewModel? dialogConfirmViewModel;

        public ObservableCollection<VocabularyItemDTO> VocabularyList { get; } = new();

        private int skip = 0;
        private int take = 10;
        private bool isLoading = false;
        private bool hasMoreData = true;

        [ObservableProperty]
        private VocabularyItemDetailDTO? vocabularyDetail;

        [ObservableProperty]
        private IEnumerable<ISeries>? series;

        public string SearchText { get; set; } = string.Empty;
        private string currentSearchText = string.Empty;

        [ObservableProperty]
        private bool isInitialLoading = true;

        public VocabularyViewModel(IShowDialogService showDialogService, IVocabularyService vocabularyService, IVoiceService voiceService)
        {
            System.Diagnostics.Debug.WriteLine("111111111111111111111111111_VocabularyViewModel1 created_111111111111111111111111111");

            _showDialogService = showDialogService;
            _vocabularyService = vocabularyService;
            _voiceService = voiceService;
        }

        ~VocabularyViewModel()
        {
            System.Diagnostics.Debug.WriteLine("111111111111111111111111111_VocabularyViewModel1 destroyed_111111111111111111111111111");
        }

        int count = 0;

        [RelayCommand]
        private async Task SearchWord()
        {
            SearchText = SearchText.Trim();

            if (SearchText == currentSearchText)
            {
                count++;
                System.Diagnostics.Debug.WriteLine($"SearchText unchanged. Count: {count}");
                return;
            }

            currentSearchText = SearchText;
            VocabularyList.Clear();
            skip = 0;
            isLoading = false;
            hasMoreData = true;
            IsInitialLoading = true; // Reset khi search mới
            await LazyLoadingGetVocabularies(currentSearchText);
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
            if (VocabularyDetail?.VocabularyId == vocabularyId)
            {
                System.Diagnostics.Debug.WriteLine("VocabularyDetail already loaded.");
                return;
            }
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
                       series.DataLabelsFormatter = point => $"{Math.Round(point.Coordinate.PrimaryValue)}%";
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
            _voiceService.SpeakText(englishWord);
        }

        [RelayCommand]
        private async Task LazyLoadingGetVocabularies(string? currentSearchText)
        {
            if (isLoading || !hasMoreData)
            {
                return;
            }
            isLoading = true;
            try
            {
                await Task.Delay(100);

                var newVocabularies = await _vocabularyService.GetAllVocabulariesAsync(skip, take, currentSearchText);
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
            VocabularyDetail = null;
            Series = null;
            DialogOfVocabularyViewModel = null;
            DialogConfirmViewModel = null;
            currentSearchText = string.Empty;
            SearchText = string.Empty;
        }
    }
}
