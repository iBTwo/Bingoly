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
        private async Task StartPractice()
        {
            if (string.IsNullOrEmpty(SelectedPracticeMode) || string.IsNullOrEmpty(SelectedPracticeType))
            {
                return;
            }
            _practiceWindowViewModel.WordsinSession!.Clear();
            _practiceWindowViewModel.DialogConfirm3 = null;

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

                    int quantity20 = SelectedSlider / 5; // 20% của total
                    int quantity10 = SelectedSlider / 10; // 10% của total

                    // Case1: từ mới thêm hôm qua (20%)
                    var case1 = await _practiceService.Case1(quantity20);
                    _practiceWindowViewModel.WordsinSession!.AddRange(case1);

                    // Case2: từ đã luyện hôm qua (20%)
                    var case2 = await _practiceService.Case2(quantity20);
                    _practiceWindowViewModel.WordsinSession!.AddRange(case2);

                    // Case3: từ yếu nhất (20%)
                    var case3 = await _practiceService.Case3(quantity20);
                    _practiceWindowViewModel.WordsinSession!.AddRange(case3);

                    // Case4: từ thành thạo (10%)
                    var case4 = await _practiceService.Case4(quantity10);
                    _practiceWindowViewModel.WordsinSession!.AddRange(case4);

                    // Case6: backbone - bù đủ để có tổng SelectedSlider từ
                    var remainingQuantity = SelectedSlider - _practiceWindowViewModel.WordsinSession!.Count;
                    var case6 = await _practiceService.Case6(remainingQuantity);
                    _practiceWindowViewModel.WordsinSession!.AddRange(case6);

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

            _practiceWindowViewModel.ShuffleWords();
            _practiceWindowViewModel.TotalQuestions = _practiceWindowViewModel.WordsinSession.Count;
            _practiceWindowViewModel.CurrentQuestionIndex = 0;
            _practiceWindowViewModel.CorrectAnswers = 0;
            _practiceWindowViewModel.IncorrectAnswers = 0;
            _practiceWindowViewModel.Accuracy = 100;
            _practiceWindowViewModel.UserAnswer = string.Empty;
            _practiceWindowViewModel.IsTextBoxEnabled = true;
            _practiceWindowViewModel.ShowContinueButton = false;
            _practiceWindowViewModel.StartTimer();
            _practiceWindowViewModel.CurrentVietnameseWord = _practiceWindowViewModel.WordsinSession[0].VietnameseWord;
            _practiceWindowViewModel.CurrentEnglishWord = _practiceWindowViewModel.WordsinSession[0].EnglishWord;
            _practiceWindowViewModel.CurrentNote = _practiceWindowViewModel.WordsinSession[0].Note;
            _practiceWindowViewModel.HintsRemaining = _practiceWindowViewModel.CurrentEnglishWord.Length / 2;

            practiceWindow.Closed += (s, e) => mainWindow.Show();
            practiceWindow.Show();
        }

        public async Task LoadCountDataAsync()
        {
            var count = await _practiceService.GetPracticeStatisticsAsync();
            TotalVocabulary = count.BelowProficient;
            TotalVocabularyFavorite = count.Favorite;
            TotalCagegory = count.Categories;
            TotalVocabularyProficient = count.Proficient;
            TotalVocabularyNew = count.NewToday;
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
