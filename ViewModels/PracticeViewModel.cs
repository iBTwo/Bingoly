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
        private readonly IShowDialogService _showDialogService;
        private readonly IVocabularyService _vocabularyService;
        private readonly EstablishViewModel _establishViewModel;

        public ObservableCollection<string> AvailableVoices { get; }


        [ObservableProperty]
        private int totalVocabulary;
        public int TotalVocabularyFavorite { get; set; }
        public int TotalCagegory { get; set; }
        [ObservableProperty]
        private int totalVocabularyProficient;
        public int TotalVocabularyNew { get; set; }
        [ObservableProperty]
        private int totalVocabularyWrong;
        [ObservableProperty]
        private int totalVocabularyPracticedToday;

        [ObservableProperty]
        private string? selectedVoice;
        public int SelectedSlider { get; set; } = 20;

        [ObservableProperty]
        private string? selectedPracticeMode;

        [ObservableProperty]
        private string? selectedPracticeType;

        [ObservableProperty]
        private DialogListCategoryViewModel? dialogListCategoryViewModel;

        [ObservableProperty]
        private string? selectedCategoryName;

        private int _selectedCategoryVocabularyCount;

        public bool CanStartPractice
        {
            get
            {
                if (string.IsNullOrEmpty(SelectedPracticeMode) || string.IsNullOrEmpty(SelectedPracticeType))
                    return false;

                return SelectedPracticeMode switch
                {
                    "Toàn bộ" => TotalVocabulary > 0,
                    "Yêu thích" => TotalVocabularyFavorite > 0,
                    "Thành thạo" => TotalVocabularyProficient > 0,
                    "Từ mới" => TotalVocabularyNew > 0,
                    "Từ sai" => TotalVocabularyWrong > 0,
                    "Thể loại" => _selectedCategoryVocabularyCount > 0,
                    _ => false
                };
            }
        }

        public PracticeViewModel
        (
            IVoiceService voiceService,
            IPracticeService practiceService,
            PracticeWindowViewModel practiceWindowViewModel,
            IShowDialogService showDialogService,
            IVocabularyService vocabularyService,
            EstablishViewModel establishViewModel
        )
        {
            _voiceService = voiceService;
            _practiceService = practiceService;
            _showDialogService = showDialogService;
            _vocabularyService = vocabularyService;

            AvailableVoices = new ObservableCollection<string>(_voiceService.GetAvailableVoices());

            SelectedVoice = AvailableVoices.FirstOrDefault()!;

            _practiceWindowViewModel = practiceWindowViewModel;
            _establishViewModel = establishViewModel;
        }

        [RelayCommand]
        private async Task StartPractice()
        {
            if (!CanStartPractice)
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
            _practiceWindowViewModel.SelectedSlider = SelectedSlider;
            switch (_practiceWindowViewModel.Mode)
            {
                case "Toàn bộ":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/eng.png";
                    await _practiceWindowViewModel.LoadWordsForAllMode();
                    break;
                case "Yêu thích":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/bookmark2.png";
                    await _practiceWindowViewModel.LoadWordsForFavoriteMode();
                    break;
                case "Thể loại":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/tag.png";
                    await _practiceWindowViewModel.LoadWordsForCategoryMode();
                    break;
                case "Thành thạo":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/medal.png";
                    await _practiceWindowViewModel.LoadWordsForProficientMode();
                    break;
                case "Từ mới":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/plant-seedling.png";
                    await _practiceWindowViewModel.LoadWordsForNewMode();
                    break;
                case "Từ sai":
                    _practiceWindowViewModel.ModeImage = "/Assets/Images/alert (2).png";
                    await _practiceWindowViewModel.LoadWordsForWrongMode();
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

            await _practiceWindowViewModel.NewPracticeSession();

            practiceWindow.Closed += async (s, e) =>
            {
                mainWindow.Show();

                // Refresh counts that can change during practice
                var count = await _practiceService.GetPracticeCountUpdateAsync();
                TotalVocabulary = count.BelowProficient;
                TotalVocabularyProficient = count.Proficient;
                TotalVocabularyWrong = count.Wrong;
                TotalVocabularyPracticedToday = count.PracticedToday;
                OnPropertyChanged(nameof(CanStartPractice));
            };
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
            TotalVocabularyWrong = count.Wrong;
            TotalVocabularyPracticedToday = count.PracticedToday;
            OnPropertyChanged(nameof(CanStartPractice));
        }

        [RelayCommand]
        private void SelectPracticeType(string type)
        {
            SelectedPracticeType = type;
            OnPropertyChanged(nameof(CanStartPractice));
        }

        [RelayCommand]
        private async Task SelectPracticeMode(string mode)
        {
            if (mode == "Thể loại")
            {
                DialogListCategoryViewModel = _showDialogService.ShowDialogListCategory((category) =>
                {
                    if (category != null)
                    {
                        SelectedCategoryName = category.CategoryName;
                        _practiceWindowViewModel.SelectedCategoryId = category.CategoryId;
                        _selectedCategoryVocabularyCount = category.TotalVocabulary;
                        SelectedPracticeMode = mode;
                        OnPropertyChanged(nameof(CanStartPractice));
                    }
                    DialogListCategoryViewModel = null;
                });
                DialogListCategoryViewModel.TotalCagegory = TotalCagegory;
                DialogListCategoryViewModel.TotalVocabulariesWithCategory = await _vocabularyService.GetVocabulariesWithCategoryCountAsync();
                return;
            }

            SelectedPracticeMode = mode;
            OnPropertyChanged(nameof(CanStartPractice));
        }

        partial void OnSelectedVoiceChanged(string? value)
        {
            _voiceService.SetVoice(value!);
        }

        [RelayCommand]
        private void PreviewVoice()
        {
            _voiceService.SetVolume(_establishViewModel.VoiceVolume);
            _voiceService.SetRate(_establishViewModel.VoiceRate);

            _voiceService.SpeakText("Hello, this is a voice preview test. Nice too meet you");
        }

        public void OnNavigatedFrom()
        {
            DialogListCategoryViewModel = null;
        }
    }
}
