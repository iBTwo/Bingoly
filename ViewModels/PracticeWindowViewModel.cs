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
        private DateTime startTime;

        public object? CurrentViewPractice { get; set; }

        public void StartTimer()
        {
            StopTimer();
            startTime = DateTime.Now;
            ElapsedTime = "00:00";

            timer = new Timer(1000);
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            var elapsed = DateTime.Now - startTime;

            Application.Current.Dispatcher.Invoke(() =>
            {
                ElapsedTime = $"{(int)elapsed.TotalMinutes:D2}:{elapsed.Seconds:D2}";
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
    }
}
