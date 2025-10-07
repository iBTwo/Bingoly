using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Bingoly.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly IStatisticService _statisticService;

        public int TotalVocabularyCount { get; private set; }
        public int ProficientVocabularyCount { get; private set; }

        public StatisticsViewModel(IStatisticService statisticService)
        {
            _statisticService = statisticService;
        }

        public async Task LoadStatisticsAsync()
        {
            var (total, proficient) = await _statisticService.GetVocabularyStatisticsAsync();
            TotalVocabularyCount = total;
            ProficientVocabularyCount = proficient;
        }

        public async Task CheckAndResetStreakAsync()
        {
            await _statisticService.CheckAndResetStreakAsync();
        }
    }
}
