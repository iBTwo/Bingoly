using Bingoly.Assets;
using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

        public ObservableCollection<VocabularyItemDTO> VocabularyList { get; } = new();

        private int skip = 0;
        private int take = 10;
        private bool isLoading = false;
        private bool hasMoreData = true;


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

        [RelayCommand]
        private void OpenDialogVocab()
        {
            DialogOfVocabularyViewModel = _showDialogService.ShowDialogVocab("/Assets/Images/plus.png", "Thêm từ vựng", () => DialogOfVocabularyViewModel = null);
        }

        [RelayCommand]
        private async Task Favorite(VocabularyItemDTO item)
        {
            var result = await _vocabularyService.UpdateFavoriteAsync(item.VocabularyId, item.IsFavorite);
            if (result.HasValue)
            {
                item.IsFavorite = result.Value;
            }
        }

        [RelayCommand]
        private void Sound(string englishWord)
        {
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

                var newVocabularies = await _vocabularyService.GetAllVocabulariesAsync(skip, take);
                var itemList = newVocabularies.ToList();

                if (itemList.Count == 0)
                {
                    hasMoreData = false;
                    return;
                }
                foreach (var item in itemList)
                {
                    VocabularyList.Add(item);
                }
                skip += itemList.Count;
                hasMoreData = itemList.Count == take;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Error loading Vocabularies.");
                hasMoreData = false;
            }
            finally
            {
                isLoading = false;
            }
        }

    }
}
