using CommunityToolkit.Mvvm.ComponentModel;

namespace Bingoly.ViewModels
{
    public partial class EstablishViewModel : ObservableObject
    {
        [ObservableProperty]
        private int dailyStudyTime = 15;

        [ObservableProperty]
        private int nonProficientWords = 10;

        [ObservableProperty]
        private int proficientWords = 10;

        [ObservableProperty]
        private bool isSoundEnabled = true;

        [ObservableProperty]
        private int voiceRate = 0;

        [ObservableProperty]
        private int voiceVolume = 100;
    }
}
