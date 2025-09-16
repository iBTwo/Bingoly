using Bingoly.Services.Interfaces;
using Bingoly.Views.Practice;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;

namespace Bingoly.ViewModels
{
    public partial class PracticeViewModel : ObservableObject
    {
        private readonly IVoiceService _voiceService;
        private readonly IPracticeService _practiceService;
        private readonly PracticeWindowViewModel _practiceWindowViewModel;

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

        public PracticeViewModel(IVoiceService voiceService, IPracticeService practiceService, PracticeWindowViewModel practiceWindowViewModel)
        {
            _voiceService = voiceService;
            _practiceService = practiceService;

            AvailableVoices = new ObservableCollection<string>(_voiceService.GetAvailableVoices());

            SelectedVoice = AvailableVoices.FirstOrDefault()!;
            cacheVoice = SelectedVoice;

            _practiceWindowViewModel = practiceWindowViewModel;
        }

        [RelayCommand]
        private void StartPractice()
        {
            if (string.IsNullOrEmpty(SelectedPracticeMode) || string.IsNullOrEmpty(SelectedPracticeType))
            {
                return;
            }

            var mainWindow = Application.Current.MainWindow;
            mainWindow.Hide();

            var practiceWindow = new PracticeWindow()
            {
                DataContext = _practiceWindowViewModel
            };
            _practiceWindowViewModel.Mode = SelectedPracticeMode;
            switch (_practiceWindowViewModel.Mode)
            {
                case "Toàn bộ":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/eng.png";
                    break;
                case "Yêu thích":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/bookmark2.png";
                    break;
                case "Thể loại":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/tag.png";
                    break;
                case "Thành thạo":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/medal.png";
                    break;
                case "Từ mới":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/plant-seedling.png";
                    break;
                case "Từ sai":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/alert (2).png";
                    break;
            }

            _practiceWindowViewModel.Type = SelectedPracticeType;
            switch (_practiceWindowViewModel.Type)
            {
                case "Text":
                    _practiceWindowViewModel.TypeImage = "/Assets/Images/edit-text.png";
                    _practiceWindowViewModel.CurrentViewPractice = new TextandListenView();
                    break;
                case "Listen":
                    _practiceWindowViewModel.TypeImage = "/Assets/Images/headphones.png";
                    _practiceWindowViewModel.CurrentViewPractice = new TextandListenView();
                    break;
                case "Choice":
                    _practiceWindowViewModel.TypeImage = "/Assets/Images/choice.png";
                    _practiceWindowViewModel.CurrentViewPractice = new ChoiceView();
                    break;
            }

            _practiceWindowViewModel.TotalQuestions = SelectedSlider;
            _practiceWindowViewModel.CurrentQuestionIndex = 0;
            _practiceWindowViewModel.CorrectAnswers = 0;
            _practiceWindowViewModel.IncorrectAnswers = 0;
            _practiceWindowViewModel.Accuracy = 100;
            _practiceWindowViewModel.StartTimer();

            practiceWindow.Closed += (s, e) => mainWindow.Show();
            practiceWindow.Show();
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
            _voiceService.SpeakText("Hello, this is a voice preview test. Nice too meet you");
        }
    }
}
