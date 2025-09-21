using Bingoly.Assets;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Timers;
using System.Windows;
using Timer = System.Timers.Timer;

namespace Bingoly.ViewModels
{
    public partial class PracticeWindowViewModel : ObservableObject
    {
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

        [RelayCommand]
        private void ClosePracticeWindow()
        {
            StopTimer();
            Application.Current.Windows.OfType<Views.Practice.PracticeWindow>().FirstOrDefault()!.Close();
        }

        //=========================================================
        public List<WordDTO>? WordsinSession { get; set; } = new();

        [ObservableProperty]
        private string? currentVietnameseWord;

        public string? CurrentEnglishWord;

        [ObservableProperty]
        private string? userAnswer;

        [ObservableProperty]
        private bool showContinueButton;

        [ObservableProperty]
        private bool shakeTextBox;

        public void ShuffleWords()
        {
            var random = new Random();
            var shuffledList = WordsinSession!.OrderBy(x => random.Next()).ToList();
            WordsinSession!.Clear();
            WordsinSession.AddRange(shuffledList);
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
            ShowContinueButton = true;
        }

        [RelayCommand]
        private void Continue()
        {
            ShowContinueButton = false;
            CurrentQuestionIndex++;
            CurrentVietnameseWord = WordsinSession![CurrentQuestionIndex].VietnameseWord;
            CurrentEnglishWord = WordsinSession![CurrentQuestionIndex].EnglishWord;
        }


    }
}
