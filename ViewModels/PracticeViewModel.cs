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


        [ObservableProperty]
        private int totalVocabulary;

        [ObservableProperty]
        private int totalVocabularyFavorite;

        [ObservableProperty]
        private int totalCagegory;

        [ObservableProperty]
        private int totalVocabularyProficient;

        [ObservableProperty]
        private int totalVocabularyNew;

        public string SelectedVoice { get; set; }
        private string? cacheVoice;
        public int SelectedSlider { get; set; } = 20;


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
