using Bingoly.Services.Interfaces;
using Bingoly.Views.Statistics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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
        }

        public async Task CheckAndResetStreakAsync()
        {
            await _statisticService.CheckAndResetStreakAsync();
        }
    }
}
