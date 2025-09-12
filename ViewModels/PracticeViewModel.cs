using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Bingoly.ViewModels
{
    public partial class PracticeViewModel : ObservableObject
    {
        private readonly IVoiceService _voiceService;

        public ObservableCollection<string> AvailableVoices { get; }

        public string SelectedVoice { get; set; }
        private string? cacheVoice;


        public PracticeViewModel(IVoiceService voiceService)
        {
            _voiceService = voiceService;

            AvailableVoices = new ObservableCollection<string>(_voiceService.GetAvailableVoices());

            SelectedVoice = AvailableVoices.FirstOrDefault()!;
            cacheVoice = SelectedVoice;

        }

        [RelayCommand]
        private void PreviewVoice()
        {
            if (!string.Equals(cacheVoice, SelectedVoice))
            {
                _voiceService.SetVoice(SelectedVoice);
                cacheVoice = SelectedVoice;
            }
            _voiceService.SpeakText("Hello, this is a voice preview test.");
        }
    }
}
