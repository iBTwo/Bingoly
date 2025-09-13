using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Bingoly.ViewModels
{
    public partial class PracticeViewModel : ObservableObject
    {
        private readonly IVoiceService _voiceService;
        private readonly IPracticeService _practiceService;

        public ObservableCollection<string> AvailableVoices { get; }


        public int TotalVocabulary { get; set; }
        public int TotalVocabularyFavorite { get; set; }
        public int TotalCagegory { get; set; }
        public int TotalVocabularyProficient { get; set; }
        public int TotalVocabularyNew { get; set; }

        public string SelectedVoice { get; set; }
        private string? cacheVoice;
        public int SelectedSlider { get; set; } = 20;

        [ObservableProperty]
        private string? selectedPracticeMode;

        [ObservableProperty]
        private string? selectedPracticeType;

        public PracticeViewModel(IVoiceService voiceService, IPracticeService practiceService)
        {
            _voiceService = voiceService;
            _practiceService = practiceService;

            AvailableVoices = new ObservableCollection<string>(_voiceService.GetAvailableVoices());

            SelectedVoice = AvailableVoices.FirstOrDefault()!;
            cacheVoice = SelectedVoice;

        }

        public async Task LoadCountDataAsync()
        {
            TotalVocabulary = await _practiceService.CountVocabulariesBelowProficientAsync();
            TotalVocabularyFavorite = await _practiceService.CountVocabulariesFavoriteAsync();
            TotalCagegory = await _practiceService.CountCategoryAsync();
            TotalVocabularyProficient = await _practiceService.CountVocabularyProficientAsync();
            TotalVocabularyNew = await _practiceService.CountVocabularyNewAsync();
        }

        [RelayCommand]
        private void SelectPracticeType(string type)
        {
            SelectedPracticeType = type;
        }

        [RelayCommand]
        private void SelectPracticeMode(string mode)
        {
            SelectedPracticeMode = mode;
        }

        [RelayCommand]
        private void PreviewVoice()
        {
            if (!string.Equals(cacheVoice, SelectedVoice, StringComparison.Ordinal))
            {
                _voiceService.SetVoice(SelectedVoice);
                cacheVoice = SelectedVoice;
            }
            _voiceService.SpeakText("Hello, this is a voice preview test.");
        }
    }
}
