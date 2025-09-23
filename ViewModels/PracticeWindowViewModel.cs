using Bingoly.Assets;
using Bingoly.Services.Interfaces;
using Bingoly.Views.Practice;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Timers;
using System.Windows;
using Timer = System.Timers.Timer;

namespace Bingoly.ViewModels
{
    public partial class PracticeWindowViewModel : ObservableObject
    {
        private readonly IShowDialogService _showDialogService;

        public PracticeWindowViewModel(IShowDialogService showDialogService)
        {
            _showDialogService = showDialogService;
        }

        public string? ModeImage { get; set; }
        public string? Mode { get; set; }
        public string? TypeImage { get; set; }
        public string? Type { get; set; }
        public int TotalQuestions { get; set; }

        [ObservableProperty]
        private int currentQuestionIndex;
        [ObservableProperty]
        private int correctAnswers;
        [ObservableProperty]
        private int incorrectAnswers;
        [ObservableProperty]
        private int accuracy;

        [ObservableProperty]
        private string? elapsedTime;

        private Timer? timer;
        private int elapsedSeconds;

        public object? CurrentViewPractice { get; set; }

        public void StartTimer()
        {
            StopTimer();
            elapsedSeconds = 0;
            ElapsedTime = "00:00";

            timer = new Timer(1000);
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            elapsedSeconds++;

            var minutes = elapsedSeconds / 60;
            var seconds = elapsedSeconds % 60;

            Application.Current.Dispatcher.Invoke(() =>
            {
                ElapsedTime = $"{minutes:D2}:{seconds:D2}";
            });
        }

        public void StopTimer()
        {
            timer?.Stop();
            timer?.Dispose();
            timer = null;
        }

        [ObservableProperty]
        private DialogConfirm2ViewModel? dialogConfirmViewModel;

        [ObservableProperty]
        private object? dialogConfirm3;

        [RelayCommand]
        private void ClosePracticeWindow()
        {
            if (DialogConfirmViewModel != null || DialogConfirm3 != null)
            {
                return;
            }

            DialogConfirmViewModel = _showDialogService.ShowDialogConfirm2(confirmed =>
            {
                DialogConfirmViewModel = null;
                if (confirmed)
                {
                    StopTimer();
                    Application.Current.Windows.OfType<PracticeWindow>().FirstOrDefault()!.Close();
                }
            });
        }

        //=========================================================
        public List<WordDTO>? WordsinSession { get; set; } = new();

        [ObservableProperty]
        private string? currentVietnameseWord;

        [ObservableProperty]
        private string? currentEnglishWord;

        [ObservableProperty]
        private string? userAnswer;

        [ObservableProperty]
        private bool showContinueButton;

        [ObservableProperty]
        private bool shakeTextBox;

        [ObservableProperty]
        private bool isCorrect;

        [ObservableProperty]
        private bool isTextBoxEnabled = true;

        [ObservableProperty]
        private string? currentNote;

        [ObservableProperty]
        private int hintsRemaining;

        public void ShuffleWords()
        {
            var shuffledList = WordsinSession!.OrderBy(x => Guid.NewGuid()).ToList();
            WordsinSession!.Clear();
            WordsinSession.AddRange(shuffledList);
        }

        [RelayCommand]
        private void ShowHint()
        {
            if (HintsRemaining <= 0)
            {
                return;
            }

            int correctLength = 0;

            for (int i = 0; i < Math.Min(UserAnswer!.Length, CurrentEnglishWord!.Length); i++)
            {
                if (char.ToLowerInvariant(UserAnswer[i]) == char.ToLowerInvariant(CurrentEnglishWord[i]))
                {
                    correctLength = i + 1;
                }
                else
                {
                    break;
                }
            }

            if (correctLength < CurrentEnglishWord.Length)
            {
                UserAnswer = CurrentEnglishWord.Substring(0, correctLength + 1);
            }

            HintsRemaining--;
        }

        [RelayCommand]
        private async Task Check()
        {
            if (string.IsNullOrWhiteSpace(UserAnswer))
            {
                ShakeTextBox = true;
                await Task.Delay(600);
                ShakeTextBox = false;
                return;
            }

            IsCorrect = string.Equals(UserAnswer.Trim(), CurrentEnglishWord, StringComparison.OrdinalIgnoreCase);

            if (IsCorrect)
            {
                CorrectAnswers++;
            }
            else
            {
                IncorrectAnswers++;
            }

            var totalAnswered = CorrectAnswers + IncorrectAnswers;
            Accuracy = totalAnswered > 0 ? (int)Math.Round((double)CorrectAnswers / totalAnswered * 100) : 100;

            CurrentQuestionIndex++;
            ShowContinueButton = true;
            IsTextBoxEnabled = false;
        }

        [RelayCommand]
        private void Continue()
        {
            if (DialogConfirm3 != null)
            {
                return;
            }

            if (CurrentQuestionIndex == WordsinSession!.Count)
            {
                StopTimer();
                DialogConfirm3 = new DialogConfirmView3();
                return;
            }
            ShowContinueButton = false;
            IsTextBoxEnabled = true;
            UserAnswer = string.Empty;
            CurrentVietnameseWord = WordsinSession![CurrentQuestionIndex].VietnameseWord;
            CurrentEnglishWord = WordsinSession![CurrentQuestionIndex].EnglishWord;
            CurrentNote = WordsinSession![CurrentQuestionIndex].Note;
            HintsRemaining = CurrentEnglishWord.Length / 2;
        }

        [RelayCommand]
        private void CloseConfirm3()
        {
            DialogConfirm3 = null;
            Application.Current.Windows.OfType<PracticeWindow>().FirstOrDefault()?.Close();
        }

    }
}
