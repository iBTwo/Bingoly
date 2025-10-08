using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;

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
        public double TotalStudyMinutes { get; private set; }

        public StatisticsViewModel(IStatisticService statisticService)
        {
            _statisticService = statisticService;
        }

        public async Task LoadStatisticsAsync()
        {
            var (total, proficient) = await _statisticService.GetVocabularyStatisticsAsync();
            TotalVocabularyCount = total;
            ProficientVocabularyCount = proficient;

            var (currentStreak, longestStreak, totalStudyHours, todayDuration) = await _statisticService.GetStreakStatisticsAsync();
            CurrentStreak = currentStreak;
            LongestStreak = longestStreak;
            TotalStudyHours = totalStudyHours;
            TotalStudyMinutes = todayDuration.TotalMinutes;

            var hasStudiedToday = await _statisticService.HasStudiedTodayAsync();
            FireImage = hasStudiedToday ? "/Assets/Images/fire.png" : "/Assets/Images/no-fire.png";
        }

        public async Task CheckAndResetStreakAsync()
        {
            await _statisticService.CheckAndResetStreakAsync();
        }
    }
}
