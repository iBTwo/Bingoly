using Bingoly.Services.Interfaces;
using Bingoly.Views.Statistics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace Bingoly.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly IStatisticService _statisticService;

        public int TotalVocabularyCount { get; private set; }
        public int ProficientVocabularyCount { get; private set; }
        public int CurrentStreak { get; private set; }
        public int LongestStreak { get; private set; }
        public int TotalStudyHours { get; private set; }
        public string FireImage { get; private set; } = string.Empty;
        public int GoalStudyMinutes { get; private set; }
        public double ActualStudyMinutes { get; private set; }
        public int GoalProficientWords { get; private set; }
        public int ActualProficientWords { get; private set; }
        public int GoalNonProficientWords { get; private set; }
        public int ActualNonProficientWords { get; private set; }

        [ObservableProperty]
        private object _currentContentView = new ProgressView();

        [ObservableProperty]
        private string _selectedTab = "Progress";

        public ISeries[] ProficiencySeries { get; private set; } = [];
        public double ProficiencyPercentage { get; private set; }
        public int NonProficientVocabularyCount { get; private set; }
        public double NonProficiencyPercentage { get; private set; }

        public StatisticsViewModel(IStatisticService statisticService)
        {
            _statisticService = statisticService;
        }

        [RelayCommand]
        private void Progress()
        {
            SelectedTab = "Progress";
            CurrentContentView = new ProgressView();
        }

        [RelayCommand]
        private void Cefr()
        {
            SelectedTab = "Cefr";
            CurrentContentView = new CefrView();
        }

        [RelayCommand]
        private void TypeofWord()
        {
            SelectedTab = "TypeofWord";
            CurrentContentView = new TypeofWordView();
        }

        public async Task LoadStatisticsAsync()
        {
            var (total, proficient) = await _statisticService.GetVocabularyStatisticsAsync();
            TotalVocabularyCount = total;
            ProficientVocabularyCount = proficient;

            var (currentStreak, longestStreak, totalStudyHours) = await _statisticService.GetStreakStatisticsAsync();
            CurrentStreak = currentStreak;
            LongestStreak = longestStreak;
            TotalStudyHours = totalStudyHours;

            var hasStudiedToday = await _statisticService.HasStudiedTodayAsync();
            FireImage = hasStudiedToday ? "/Assets/Images/fire.png" : "/Assets/Images/no-fire.png";

            var (goalMinutes, actualMinutes, goalProficient, actualProficient, goalNonProficient, actualNonProficient) = await _statisticService.GetDailyGoalProgressAsync();
            GoalStudyMinutes = goalMinutes;
            ActualStudyMinutes = actualMinutes;
            GoalProficientWords = goalProficient;
            ActualProficientWords = actualProficient;
            GoalNonProficientWords = goalNonProficient;
            ActualNonProficientWords = actualNonProficient;

            // fix cái này vì mỗi lần navigation đến thì đều gọi Progesschart mặc dù nó ko có hiển thị
            ProgressChart();
        }

        private void ProgressChart()
        {
            NonProficientVocabularyCount = TotalVocabularyCount - ProficientVocabularyCount;

            if (TotalVocabularyCount > 0)
            {
                ProficiencyPercentage = (double)ProficientVocabularyCount / TotalVocabularyCount * 100;
                NonProficiencyPercentage = (double)NonProficientVocabularyCount / TotalVocabularyCount * 100;
            }
            else
            {
                ProficiencyPercentage = 0;
                NonProficiencyPercentage = 0;
            }

            ProficiencySeries =
            [
                new PieSeries<double>
                {
                    Values = [ProficientVocabularyCount],
                    Fill = new SolidColorPaint(SKColor.Parse("#10BC16")),
                    InnerRadius = 85,
                    IsHoverable = false
                },
                new PieSeries<double>
                {
                    Values = [NonProficientVocabularyCount],
                    Fill = new SolidColorPaint(SKColor.Parse("#FDC927")),
                    InnerRadius = 85,
                    IsHoverable = false
                }
            ];
        }

        public async Task CheckAndResetStreakAsync()
        {
            await _statisticService.CheckAndResetStreakAsync();
        }
    }
}
